// Builds CleanHit.esm with Mutagen (no Creation Kit).
//   dotnet run -c Release -- <Starfield Data folder> <output folder> <Scripts\Source folder>
//
// Records (all new; no vanilla record is edited):
//   QUST CleanHit_Quest              start-game enabled; script CleanHit:QuestScript ("running" notice, reads the debug Gameplay Option); two aliases:
//        Player (forced to the player)  no spells since 0.1.7 (it carried CleanHit_CloakSpell before)
//        Targets (collection)           -> CleanHit_Managed + CleanHit_FragileHeadSpell, script CleanHit:TargetsScript
//   SPEL CleanHit_CloakSpell         ability: cloak that applies CleanHit_FindSpell around the player
//   SPEL CleanHit_FindSpell          the cloak's spell; its conditions pick living, loaded, non-essential actors (hostility is marked by CleanHit:TargetsScript)
//   MGEF CleanHit_FindMGEF           script effect CleanHit:FindEffectScript: adds the actor to Targets
//   SPEL CleanHit_FragileHeadSpell   ability on Targets members: head condition max -95, so one head hit breaks it
//   SPEL CleanHit_KillSpell          cast by the player at a broken-headed target; damage = kill credited to the player
//   KYWD CleanHit_Managed            on Targets members; only the old cloak's conditions test it (the probe script logs it)
//   FLST CleanHit_ScanKeywords       ActorTypeHuman + ActorTypeCreature: unused since 0.1.9 (the finder quest's conditions name the keywords)
//   GLOB CleanHit_Debug             unused since 0.1.11 except in the probe effect's condition (debug messages are the GMOP)
//   MGEF CleanHit_ProbeMGEF          debug-only second effect on CleanHit_FindSpell (script CleanHit:ProbeEffectScript)
//   MGEF CleanHit_DebugToggleMGEF    script CleanHit:DebugToggleEffectScript: since 0.1.11 only points to the Gameplay Option
//   ALCH CleanHit_DebugToggle        "Clean Hit Debug Toggle" Aid item (0.1.8; the console can't find the quest by name)
//   GMOP CleanHit_Option_Debug       0.1.11: Gameplay Options > Clean Hit > Show Debug Messages (default OFF), in group
//                                    CleanHit_Options; replaces the Debug Toggle item (still built, taken back on load)
//   GMOP CleanHit_Option_StealthOnly 1.1.0: Gameplay Options > Clean Hit > Only Unseen Enemies (default OFF), listed
//                                    first in CleanHit_Options; read by both scripts
//   GMOP CleanHit_Option_HelmetsProtect 1.2.0: Gameplay Options > Clean Hit > Helmets Protect (default OFF), second in
//                                    CleanHit_Options; read by both scripts (TargetsScript also reads vanilla CNDF 0BEA53)
//   QUST CleanHit_FinderQuest        0.1.9: restarted by each scan; the game fills its Found collection with the closest
//                                    living, loaded, non-essential humans and creatures (FLST CleanHit_ScanKeywords unused since)
// Each magic effect and spell is a copy of a vanilla record of the same kind, so the record layout matches.
using System.Text.RegularExpressions;
using BuildKit;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Masters;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;
using Noggog;

if (args.Length < 3)
{
    Console.Error.WriteLine("usage: CleanHit.Builder <Starfield Data folder> <output folder> <Scripts\\Source folder>");
    return 2;
}
var (dataDir, outDir, scriptDir) = (args[0], args[1], args[2]);
// BuildKit (0.1.12): GameData opens the master for writing (master flags, ONAM); the overlay below stays for lookups.
using var game = new GameData(dataDir);
game.Open("Starfield.esm");
using var sf = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(dataDir, "Starfield.esm"), StarfieldRelease.Starfield);
const ushort CkFormVersion = Plugin.CkFormVersion;

var vanilla = new Dictionary<string, IStarfieldMajorRecordGetter>(StringComparer.OrdinalIgnoreCase);
foreach (var r in sf.EnumerateMajorRecords<IStarfieldMajorRecordGetter>())
    if (r.EditorID != null) vanilla.TryAdd(r.EditorID, r);
T V<T>(string editorId) where T : class, IStarfieldMajorRecordGetter =>
    vanilla.TryGetValue(editorId, out var r) ? r as T ?? throw new Exception($"{editorId} is a {r.GetType().Name}, not {typeof(T).Name}")
        : throw new Exception($"Starfield.esm has no record {editorId}");

var player = new FormKey(sf.ModKey, 0x000014);
var health = V<IActorValueInformationGetter>("Health").FormKey;
// HealthAnimHeadCondition is defined by the engine (the name is in Starfield.exe), not in Starfield.esm.
var headCondition = new FormKey(sf.ModKey, 0x00038A);
var weaponTypeEM = V<IKeywordGetter>("WeaponTypeEM").FormKey;

var mod = Plugin.New("CleanHit.esm", PluginStyle.Light, "taosecurity",
    "Clean Hit: a head hit that breaks a hostile NPC's head eliminates it, with normal kill XP.");
var modKey = mod.ModKey;
mod.ModHeader.InteriorCellCount = 0;

T Add<T>(T rec) where T : IStarfieldMajorRecordInternal { rec.FormVersion = CkFormVersion; return rec; }

// ---- records -----------------------------------------------------------------------------------
var quest = Add(mod.Quests.AddNew("CleanHit_Quest"));
// A plain vanilla keyword as the template, so CNAM/TNAM/FNAM are written as the Creation Kit writes them.
var keywordTemplate = sf.Keywords.First(k => k.EditorID == "WeaponTypeEM");
var managed = Add(mod.Keywords.DuplicateInAsNewRecord(keywordTemplate));
managed.EditorID = "CleanHit_Managed";

MagicEffect CopyEffect(IMagicEffectGetter template, string editorId)
{
    var m = Add(mod.MagicEffects.DuplicateInAsNewRecord(template));
    m.EditorID = editorId;
    m.Name = editorId;
    m.Description = "";
    m.Keywords = null;
    m.Conditions.Clear();
    m.Sounds?.Clear();
    // Drop every optional link the template carried (hit shader, art, explosion, light, ...), so no
    // visual or sound from the vanilla effect comes along. Links this plugin needs are set afterwards.
    foreach (var p in typeof(MagicEffect).GetProperties())
        if (p.GetValue(m) is IFormLinkGetter link && !link.IsNull)
            ((dynamic)link).SetTo(FormKey.Null);
    return m;
}
Spell CopySpell(string editorId, Spell.SpellType type, CastType cast, TargetType target)
{
    var s = Add(mod.Spells.DuplicateInAsNewRecord(V<ISpellGetter>("DetectLifeSpell")));
    s.EditorID = editorId;
    s.Name = editorId;
    s.Description = "";
    s.Type = type;
    s.CastType = cast;
    s.TargetType = target;
    s.Effects.Clear();
    return s;
}
Condition Cond<TData>(TData data, float value = 0, CompareOperator op = CompareOperator.EqualTo) where TData : ConditionData =>
    new ConditionFloat { Data = data, ComparisonValue = value, CompareOperator = op };
Condition CondOr<TData>(TData data, float value = 0) where TData : ConditionData =>
    new ConditionFloat { Data = data, ComparisonValue = value, CompareOperator = CompareOperator.EqualTo, Flags = Condition.Flag.OR };

// Script effect the cloak applies. Template: a vanilla script effect with the cloak spell's cast/target type.
var findTemplate = sf.MagicEffects.First(m => m.Archetype is { Type: MagicEffectArchetype.TypeEnum.Script }
    && m.CastType == CastType.Concentration && m.TargetType == TargetType.Touch);
var findEffect = CopyEffect(findTemplate, "CleanHit_FindMGEF");
findEffect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.Script };
findEffect.Flags = MagicEffect.Flag.NoHitEvent | MagicEffect.Flag.NoArea | MagicEffect.Flag.Painless | MagicEffect.Flag.HideInUI;

var findSpell = CopySpell("CleanHit_FindSpell", Spell.SpellType.Spell, CastType.Concentration, TargetType.Touch); // as DetectLifeSpell
findSpell.Flags = Spell.Flag.IgnoreResistance | Spell.Flag.NoAbsorbOrReflect | Spell.Flag.AreaEffectIgnoresLOS;
findSpell.Effects.Add(new Effect
{
    BaseEffect = findEffect.ToNullableLink(),
    Data = new EffectData { Magnitude = 1, Duration = 1 },
    Conditions = new ExtendedList<Condition>
    {
        Cond(new HasLoaded3DConditionData(), 1),
        Cond(new GetDisabledConditionData()),
        Cond(new GetDeadConditionData()),
        Cond(new IsEssentialConditionData()),
        // No hostility check here (0.1.6): the cloak tests these conditions only when it first reaches an actor,
        // so NPCs reached while friendly were never picked up after turning hostile (test 20261030c, UC Marines).
        // CleanHit:TargetsScript marks hostility (when tracked, on combat with the player, on a hostile hit) and keeps the mark.
        Cond(MakeKeyword(managed.FormKey)),
        Cond(MakeHasEffect(findEffect.FormKey)),
        // Actors whose head is already at or near 0 (or that have no head condition) are left alone.
        Cond(MakePercent(headCondition), 0.1f, CompareOperator.GreaterThanOrEqualTo),
    },
});

var cloakEffect = CopyEffect(V<IMagicEffectGetter>("DetectLifeCloakEffect"), "CleanHit_CloakMGEF");
cloakEffect.Archetype = new MagicEffectCloakArchetype { Association = findSpell.ToLink<ISpellGetter>() };
cloakEffect.Flags = MagicEffect.Flag.NoHitEvent | MagicEffect.Flag.NoDuration | MagicEffect.Flag.HideInUI;
var cloakSpell = CopySpell("CleanHit_CloakSpell", Spell.SpellType.Ability, CastType.ConstantEffect, TargetType.Self);
// Cloak radius: 400 (SKK Headshot Any Actor's value) missed rooftop pistol shots in test 20261030c. A Terrormorph
// 16 m away was reached at 400, so the unit is at least 4 cm; the probe and tracking lines log distances in meters.
cloakSpell.Effects.Add(new Effect { BaseEffect = cloakEffect.ToNullableLink(), Data = new EffectData { Magnitude = 1000 } });

var fragileEffect = CopyEffect(V<IMagicEffectGetter>("abFortifyStrafeSpeed"), "CleanHit_FragileHeadMGEF"); // a peak value modifier
fragileEffect.SecondActorValue.SetTo(headCondition);
fragileEffect.Flags = MagicEffect.Flag.Recover | MagicEffect.Flag.Detrimental | MagicEffect.Flag.NoDuration
    | MagicEffect.Flag.NoArea | MagicEffect.Flag.HideInUI;
var fragileSpell = CopySpell("CleanHit_FragileHeadSpell", Spell.SpellType.Ability, CastType.ConstantEffect, TargetType.Self);
fragileSpell.Effects.Add(new Effect { BaseEffect = fragileEffect.ToNullableLink(), Data = new EffectData { Magnitude = 95 } });

// Health damage cast by the player: the same kind of effect vanilla legendary weapon effects cast from scripts.
var killEffect = CopyEffect(V<IMagicEffectGetter>("DamageHealthContact"), "CleanHit_KillMGEF");
killEffect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.ValueModifier };
killEffect.SecondActorValue.SetTo(health);
killEffect.Flags = MagicEffect.Flag.Hostile | MagicEffect.Flag.Detrimental | MagicEffect.Flag.NoDuration
    | MagicEffect.Flag.NoArea | MagicEffect.Flag.HideInUI;
var killSpell = CopySpell("CleanHit_KillSpell", Spell.SpellType.Spell, CastType.FireAndForget, TargetType.Touch);
killSpell.Flags = Spell.Flag.IgnoreResistance | Spell.Flag.NoAbsorbOrReflect;
killSpell.Effects.Add(new Effect { BaseEffect = killEffect.ToNullableLink(), Data = new EffectData { Magnitude = 1000000 } });

// ---- debug records (0.1.3; created last so earlier FormIDs stay the same) ---------------------------
// MQ101Debug as the template: a vanilla short global whose value is 0 (the game only acts on 1).
var debugGlobal = Add(mod.Globals.DuplicateInAsNewRecord(sf.Globals.First(g => g.EditorID == "MQ101Debug")));
debugGlobal.EditorID = "CleanHit_Debug";
var probeEffect = CopyEffect(findTemplate, "CleanHit_ProbeMGEF");
probeEffect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.Script };
probeEffect.Flags = findEffect.Flags;

// Debug only: logs every loaded, living actor in range with the values the find conditions test,
// so a log shows why an actor was or wasn't picked.
findSpell.Effects.Add(new Effect
{
    BaseEffect = probeEffect.ToNullableLink(),
    Data = new EffectData { Magnitude = 1, Duration = 1 },
    Conditions = new ExtendedList<Condition>
    {
        Cond(MakeGlobal(debugGlobal.FormKey), 1),
        Cond(new HasLoaded3DConditionData(), 1),
        Cond(new GetDeadConditionData()),
        Cond(MakeHasEffect(probeEffect.FormKey)),
    },
});

// ---- scan list (0.1.7; created last so earlier FormIDs stay the same) ------------------------------
// FindAllReferencesWithKeyword takes a keyword or a form list; these keywords sit on the races, not the NPCs.
var scanKeywords = Add(mod.FormLists.AddNew("CleanHit_ScanKeywords"));
foreach (var (kw, race) in new[] { ("ActorTypeHuman", "HumanRace"), ("ActorTypeCreature", "TerrormorphRace") })
{
    var k = V<IKeywordGetter>(kw);
    if (V<IRaceGetter>(race).Keywords?.Any(x => x.FormKey == k.FormKey) != true)
        throw new Exception($"{race} lacks {kw}: the scan would miss it. It has: " + string.Join(", ",
            V<IRaceGetter>(race).Keywords?.Select(x => sf.Keywords.TryGetValue(x.FormKey, out var r) ? r.EditorID : x.FormKey.ToString()) ?? []));
    scanKeywords.Items.Add(k);
}

// ---- debug toggle Aid item (0.1.8; created last so earlier FormIDs stay the same) -------------------
// The console can't find CleanHit_Quest by name (test 20261102a), so "cqf CleanHit_Quest SetDebug 1" never worked.
// The item is a vanilla script effect plus a copy of Aid_EmergencyKit.
var toggleTemplate = sf.MagicEffects.First(m => m.Archetype is { Type: MagicEffectArchetype.TypeEnum.Script }
    && m.CastType == CastType.FireAndForget && m.VirtualMachineAdapter != null);
var toggleEffect = CopyEffect(toggleTemplate, "CleanHit_DebugToggleMGEF");
toggleEffect.Name = "Clean Hit Debug Toggle";
toggleEffect.Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.Script };
toggleEffect.Flags = MagicEffect.Flag.HideInUI | MagicEffect.Flag.NoDuration | MagicEffect.Flag.NoMagnitude
    | MagicEffect.Flag.NoArea | MagicEffect.Flag.Painless;
var toggleItem = Add(mod.Ingestibles.DuplicateInAsNewRecord(V<IIngestibleGetter>("Aid_EmergencyKit")));
toggleItem.EditorID = "CleanHit_DebugToggle";
toggleItem.Name = "Clean Hit Debug Toggle";
toggleItem.Description = "No longer used: Clean Hit's debug messages are in Settings > Gameplay Options > Clean Hit (0.1.11).";
var padBook = sf.Books.First(b => b.Model?.File.GivenPath == @"Items\DataSlate\DataSlate01.nif" && b.ObjectBounds != null);
toggleItem.Model = new Model { File = @"Items\DataSlate\DataSlate01.nif" };
toggleItem.ObjectBounds = padBook.ObjectBounds!.DeepCopy();
toggleItem.Transforms = null;
toggleItem.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>> { V<IKeywordGetter>("ObjectTypeAid").ToLink() };
toggleItem.Value = 0;
toggleItem.Weight = 0f;
// Keep the Emergency Kit's first effect entry (EFIT, EFIF, MUID): a bare entry never applies in game.
var toggleEntry = toggleItem.Effects[0];
toggleEntry.BaseEffect.SetTo(toggleEffect);
toggleEntry.Conditions.Clear();
toggleEntry.Duration.Clear();
toggleItem.Effects.Clear();
toggleItem.Effects.Add(toggleEntry);

// ---- finder quest (0.1.9; created last so earlier FormIDs stay the same) ---------------------------
// The 0.1.7 scan (FindAllReferencesWithKeyword + ActorTypeHuman/ActorTypeCreature) never found anyone: those keywords
// sit on the races, and that search only matched refs/base objects. Test 20261102c tracked nobody in The Den; the
// 0.1.7 "tracking" lines in 20261102a came from the old cloak still running in that save (robots, 388 m, unloaded refs).
// Instead, CleanHit:TargetsScript restarts this quest every scan; the game fills Found with the closest matching
// actors in the loaded area. Layout as vanilla OE_MP_AcelesPatrol "BiomePredators" (loaded area, actors only,
// HasKeyword condition, initial fill count), closest to the forced Player alias as SQ_CCT_Enviro_Ambusher does.
// Condition HasKeyword on an actor also sees its race's keywords.
const byte FinderMaxFill = 40;
var finder = Add(mod.Quests.AddNew("CleanHit_FinderQuest"));
finder.Name = "CleanHit_FinderQuest";
finder.UnusedConditions = new();
finder.Data = new QuestData { Flags = 0 };
var foundConditions = new ExtendedList<Condition>
{
    // (human OR creature) AND alive AND enabled AND 3D loaded AND not essential AND head can break
    CondOr(MakeKeyword(V<IKeywordGetter>("ActorTypeHuman").FormKey), 1),
    Cond(MakeKeyword(V<IKeywordGetter>("ActorTypeCreature").FormKey), 1),
    Cond(new GetDeadConditionData()),
    Cond(new GetDisabledConditionData()),
    Cond(new HasLoaded3DConditionData(), 1),
    Cond(new IsEssentialConditionData()),
    Cond(MakePercent(headCondition), 0.1f, CompareOperator.GreaterThanOrEqualTo),
};
foreach (var c in foundConditions) c.Data.RunOnType = Condition.RunOnType.Subject;
finder.Aliases = new()
{
    new QuestReferenceAlias
    {
        ID = 0, Name = "Player", ForcedReference = new FormLinkNullable<IPlacedGetter>(player), ALFG = 0,
        VoiceTypes = new FormLinkNullable<IAliasVoiceTypeGetter>(FormKey.Null),
    },
    new QuestCollectionAlias
    {
        Collection = { new CollectionAlias
        {
            ID = 1, MaxInitialFillCount = FinderMaxFill, ALAM = 0,
            ReferenceAlias = new QuestReferenceAlias
            {
                ID = 1, Name = "Found", ALFG = 0, ClosestToAlias = 0,
                // AllowReserved: NPCs held by other quests' aliases (most named NPCs) can still be found.
                Flags = AQuestAlias.Flag.Optional | AQuestAlias.Flag.MatchingRefInLoadedArea
                    | AQuestAlias.Flag.MatchingRefForActorsOnly | AQuestAlias.Flag.AllowReserved,
                VoiceTypes = new FormLinkNullable<IAliasVoiceTypeGetter>(FormKey.Null),
                Conditions = foundConditions,
            },
        } },
    },
};

// ---- gameplay option (0.1.11; created last so earlier FormIDs stay the same) -----------------------
// Settings > Gameplay Options > Clean Hit > Show Debug Messages replaces the Debug Toggle Aid item (0.1.8-0.1.10),
// which the quest script now takes back. CleanHit_Debug (GLOB)
// stays only for the unused probe spell's condition.
// 0.1.12: BuildKit's switch, "Show Debug Messages (PC only)" (the Debug script does nothing on Xbox and PlayStation).
var debugOption = GameplayOptions.Debug(mod, "CleanHit_Option_Debug",
    "Clean Hit's log lines on screen: the scan count, \"in combat\", each hit on a tracked NPC and each elimination");
// 1.1.0 (a Nexus request, 2026-11-28): takedowns only on enemies that haven't seen the player. Same two-space indent
// as BuildKit's debug switch name.
var stealthOption = GameplayOptions.Bool(mod, "CleanHit_Option_StealthOnly", "  Only Unseen Enemies",
    "When set to ENABLE, a headshot takes out an enemy only while that enemy hasn't spotted you. Once it has seen you " +
    "or is fighting you, a headshot doesn't take it out until it calms down. Enemies that haven't seen you still count.",
    false);
// 1.2.0 (a Nexus request, 2026-11-29): no takedown while the enemy's spacesuit helmet shows. The test is the vanilla
// condition form the game uses to show helmets, so hidden helmets (breathable air, settlements) and hats don't count.
var helmetOption = GameplayOptions.Bool(mod, "CleanHit_Option_HelmetsProtect", "  Helmets Protect",
    "When set to ENABLE, a noggin shot doesn't take out an enemy whose spacesuit helmet you can see. A helmet the game " +
    "hides in breathable air doesn't protect, and hats and caps never do.",
    false);
GameplayOptions.Group(mod, "CleanHit_Options", "Clean Hit", [stealthOption, helmetOption, debugOption]);
var showHelmet = V<IConditionRecordGetter>("ActorShouldShowSpacesuitHelmet").FormKey; // CNDF 0BEA53

// ---- quest ---------------------------------------------------------------------------------------
quest.Name = "CleanHit_Quest";
quest.UnusedConditions = new();
quest.Data = new QuestData { Flags = Quest.Flag.StartGameEnabled | Quest.Flag.StartsEnabled };
quest.Aliases = new()
{
    new QuestReferenceAlias
    {
        // ALFG and the empty voice type are written as the Creation Kit writes them.
        ID = 0, Name = "Player", ForcedReference = new FormLinkNullable<IPlacedGetter>(player), ALFG = 0,
        VoiceTypes = new FormLinkNullable<IAliasVoiceTypeGetter>(FormKey.Null),
        // No spells since 0.1.7: the cloak missed nearby NPCs; CleanHit:TargetsScript scans instead
        // (and removes the cloak from saves that still have it). The cloak records stay so FormIDs don't move.
    },
    new QuestCollectionAlias
    {
        Collection = { new CollectionAlias
        {
            ID = 1, ALAM = 0,
            ReferenceAlias = new QuestReferenceAlias
            {
                ID = 1, Name = "Targets", Flags = AQuestAlias.Flag.Optional, ALFG = 0,
                VoiceTypes = new FormLinkNullable<IAliasVoiceTypeGetter>(FormKey.Null),
                Keywords = new() { managed.ToLink() },
                Spells = new() { fragileSpell.ToLink() },
            },
        } },
    },
};

// ---- scripts ---------------------------------------------------------------------------------------
// Every property without a default value in the .psc must be mapped here (the names are checked, not the record types).
ScriptEntry Script(string name, string file, Dictionary<string, (FormKey Key, short Alias)> props)
{
    var src = File.ReadAllText(Path.Combine(scriptDir, file));
    var declared = Regex.Matches(src, @"^\s*[\w:]+\s+Property\s+(\w+)\s+Auto", RegexOptions.Multiline | RegexOptions.IgnoreCase)
        .Select(m => m.Groups[1].Value).ToList();
    var missing = declared.Except(props.Keys, StringComparer.OrdinalIgnoreCase).ToList();
    var extra = props.Keys.Except(declared, StringComparer.OrdinalIgnoreCase).ToList();
    if (missing.Count + extra.Count > 0) throw new Exception($"{name}: unmapped [{string.Join(",", missing)}] unknown [{string.Join(",", extra)}]");
    var entry = new ScriptEntry { Name = name, Flags = ScriptEntry.Flag.Local };
    foreach (var (prop, (key, alias)) in props.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
        entry.Properties.Add(new ScriptObjectProperty { Name = prop, Object = new FormLink<IStarfieldMajorRecordGetter>(key), Alias = alias });
    Console.WriteLine($"  {name}: {entry.Properties.Count} properties");
    return entry;
}
const short NoAlias = -1;
var targetsScript = Script("CleanHit:TargetsScript", @"CleanHit\TargetsScript.psc", new()
{
    ["PlayerRef"] = (player, NoAlias),
    ["HealthAnimHeadCondition"] = (headCondition, NoAlias),
    ["WeaponTypeEM"] = (weaponTypeEM, NoAlias),
    ["CleanHit_KillSpell"] = (killSpell.FormKey, NoAlias),
    ["CleanHit_Option_Debug"] = (debugOption.FormKey, NoAlias),
    ["CleanHit_Option_StealthOnly"] = (stealthOption.FormKey, NoAlias),
    ["CleanHit_Option_HelmetsProtect"] = (helmetOption.FormKey, NoAlias),
    ["ActorShouldShowSpacesuitHelmet"] = (showHelmet, NoAlias),
    ["CleanHit_CloakSpell"] = (cloakSpell.FormKey, NoAlias),
    ["CleanHit_FinderQuest"] = (finder.FormKey, NoAlias),
    ["CleanHit_Found"] = (finder.FormKey, 1),
});
// Properties with a default in the scripts (KillSpellWait, HeadRecheckWait, ScanRadius, ScanInterval, SeenGrace and SameShotGap in TargetsScript; ModVersion in QuestScript) are left out of the
// regex, because they have "= value" before Auto.
quest.VirtualMachineAdapter = new QuestAdapter
{
    Version = 6, ObjectFormat = 2,
    Scripts = { Script("CleanHit:QuestScript", @"CleanHit\QuestScript.psc", new()
    {
        ["CleanHit_Option_Debug"] = (debugOption.FormKey, NoAlias),
        ["CleanHit_Option_StealthOnly"] = (stealthOption.FormKey, NoAlias),
        ["CleanHit_Option_HelmetsProtect"] = (helmetOption.FormKey, NoAlias),
        ["CleanHit_DebugToggle"] = (toggleItem.FormKey, NoAlias),
    }) },
    Aliases = { new QuestFragmentAlias
    {
        Version = 6, ObjectFormat = 2,
        Property = new ScriptObjectProperty { Name = "", Object = quest.ToLink<IStarfieldMajorRecordGetter>(), Alias = 1 },
        Scripts = { targetsScript },
    } },
};
findEffect.VirtualMachineAdapter = new VirtualMachineAdapter
{
    Version = 6, ObjectFormat = 2,
    Scripts = { Script("CleanHit:FindEffectScript", @"CleanHit\FindEffectScript.psc", new() { ["Targets"] = (quest.FormKey, 1) }) },
};
toggleEffect.VirtualMachineAdapter = new VirtualMachineAdapter
{
    Version = 6, ObjectFormat = 2,
    Scripts = { Script("CleanHit:DebugToggleEffectScript", @"CleanHit\DebugToggleEffectScript.psc", new()) },
};
probeEffect.VirtualMachineAdapter = new VirtualMachineAdapter
{
    Version = 6, ObjectFormat = 2,
    Scripts = { Script("CleanHit:ProbeEffectScript", @"CleanHit\ProbeEffectScript.psc", new()
    {
        ["PlayerRef"] = (player, NoAlias),
        ["HealthAnimHeadCondition"] = (headCondition, NoAlias),
        ["CleanHit_Managed"] = (managed.FormKey, NoAlias),
    }) },
};

// Every vanilla spell effect carries EFIF and a MUID unique within its spell. New Effect objects have neither,
// and in game such effects never applied (0.1.1: no target was ever found).
foreach (var spell in mod.Spells)
{
    for (var i = 0; i < spell.Effects.Count; i++)
    {
        spell.Effects[i].EFIF ??= 0;
        spell.Effects[i].MUID ??= i + 1;
    }
}

// ---- write ---------------------------------------------------------------------------------------
// The ID lock (Builder\ids.lock.json, committed) keeps every FormID where 0.1.11 put it.
Console.WriteLine(IdLock.Apply(mod, Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ids.lock.json")));
var outPath = PluginWriter.Write(mod, outDir, game);
Console.WriteLine($"Wrote {outPath} ({new FileInfo(outPath).Length} bytes): {mod.EnumerateMajorRecords().Count()} records, find-effect template {findTemplate.EditorID}");
return 0;

// ---- condition helpers ---------------------------------------------------------------------------
static GetGlobalValueConditionData MakeGlobal(FormKey g) { var d = new GetGlobalValueConditionData(); d.FirstParameter.Link.SetTo(g); return d; }
static HasKeywordConditionData MakeKeyword(FormKey kw) { var d = new HasKeywordConditionData(); d.FirstParameter.Link.SetTo(kw); return d; }
static HasMagicEffectConditionData MakeHasEffect(FormKey m) { var d = new HasMagicEffectConditionData(); d.FirstParameter.Link.SetTo(m); return d; }
static GetValuePercentConditionData MakePercent(FormKey av) { var d = new GetValuePercentConditionData(); d.FirstParameter.SetTo(av); return d; }
