// Builds CleanHit.esm with Mutagen (no Creation Kit).
//   dotnet run -c Release -- <Starfield Data folder> <output folder> <Scripts\Source folder>
//
// Records (all new; no vanilla record is edited):
//   QUST CleanHit_Quest              start-game enabled; script CleanHit:QuestScript ("running" notice, reads the three Gameplay Options); two aliases:
//        Player (forced to the player)
//        Targets (collection)           -> CleanHit_FragileHeadSpell, script CleanHit:TargetsScript
//   SPEL CleanHit_FragileHeadSpell   ability on Targets members: head condition max -95, so one head hit breaks it
//   MGEF CleanHit_FragileHeadMGEF    the effect of CleanHit_FragileHeadSpell
//   SPEL CleanHit_KillSpell          cast by the player at a broken-headed target; damage = kill credited to the player
//   MGEF CleanHit_KillMGEF           the effect of CleanHit_KillSpell
//   GMOG CleanHit_Options            the Gameplay Options group "Clean Hit" that holds the three options below
//   GMOP CleanHit_Option_Debug       Gameplay Options > Clean Hit > Show Debug Messages (PC only) (default OFF), in group CleanHit_Options
//   GMOP CleanHit_Option_StealthOnly Gameplay Options > Clean Hit > Only Unseen Enemies (default OFF), listed first in CleanHit_Options;
//                                    read by both scripts
//   GMOP CleanHit_Option_HelmetsProtect Gameplay Options > Clean Hit > Helmets Protect (default OFF), second in CleanHit_Options;
//                                    read by both scripts (TargetsScript also reads vanilla CNDF 0BEA53)
//   QUST CleanHit_FinderQuest        restarted by each scan; the game fills its Found collection with the closest
//                                    living, loaded, non-essential humans and creatures
// 1.2.1 (user, 2026-11-30: no legacy records) removed the ten records kept only for old test saves: the 0.1.6 cloak
// (CleanHit_CloakSpell/MGEF, CleanHit_FindSpell/MGEF, CleanHit_ProbeMGEF, CleanHit_Managed), the CleanHit_Debug global,
// the CleanHit_ScanKeywords form list and the 0.1.8 Aid toggle (CleanHit_DebugToggle, CleanHit_DebugToggleMGEF).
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
    "One shot to the noggin eliminates a hostile enemy. You get the usual XP.");
var modKey = mod.ModKey;
mod.ModHeader.InteriorCellCount = 0;

T Add<T>(T rec) where T : IStarfieldMajorRecordInternal { rec.FormVersion = CkFormVersion; return rec; }

// ---- records -----------------------------------------------------------------------------------
var quest = Add(mod.Quests.AddNew("CleanHit_Quest"));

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

// ---- finder quest ----------------------------------------------------------------------------------
// FindAllReferencesWithKeyword with ActorTypeHuman/ActorTypeCreature finds nobody, because those keywords sit on the
// races (test 20261102c). Instead, CleanHit:TargetsScript restarts this quest every scan; the game fills Found with
// the closest matching actors in the loaded area. Layout as vanilla OE_MP_AcelesPatrol "BiomePredators" (loaded area, actors only,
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

// ---- gameplay options ------------------------------------------------------------------------------
// BuildKit's switch, "Show Debug Messages (PC only)" (the Debug script does nothing on Xbox and PlayStation).
var debugOption = GameplayOptions.Debug(mod, "CleanHit_Option_Debug",
    "Clean Hit's log lines on screen: the scan count, \"in combat\", each hit on a tracked NPC and each elimination");
// 1.1.0 (a Nexus request, 2026-11-28): takedowns only on enemies that haven't seen the player. Same two-space indent
// as BuildKit's debug switch name.
var stealthOption = GameplayOptions.Bool(mod, "CleanHit_Option_StealthOnly", "  Only Unseen Enemies",
    "When set to ENABLE, you have to remain unseen to take advantage of shots to the noggin. An enemy that has spotted " +
    "you is no longer vulnerable until combat ends and it loses track of you.",
    false);
// 1.2.0 (a Nexus request, 2026-11-29): no takedown while the enemy's spacesuit helmet shows. The test is the vanilla
// condition form the game uses to show helmets, so hidden helmets (breathable air, settlements) and hats don't count.
var helmetOption = GameplayOptions.Bool(mod, "CleanHit_Option_HelmetsProtect", "  Helmets Protect",
    "When set to ENABLE, NPCs with visible helmets are not vulnerable. A helmet that the game hides in breathable air " +
    "gives no protection. Hats and caps never protect.",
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
    }) },
    Aliases = { new QuestFragmentAlias
    {
        Version = 6, ObjectFormat = 2,
        Property = new ScriptObjectProperty { Name = "", Object = quest.ToLink<IStarfieldMajorRecordGetter>(), Alias = 1 },
        Scripts = { targetsScript },
    } },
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
// The ID lock (Builder\ids.lock.json, committed) keeps every FormID where it was.
Console.WriteLine(IdLock.Apply(mod, Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ids.lock.json")));
var outPath = PluginWriter.Write(mod, outDir, game);
Console.WriteLine($"Wrote {outPath} ({new FileInfo(outPath).Length} bytes): {mod.EnumerateMajorRecords().Count()} records");
return 0;

// ---- condition helpers ---------------------------------------------------------------------------
static HasKeywordConditionData MakeKeyword(FormKey kw) { var d = new HasKeywordConditionData(); d.FirstParameter.Link.SetTo(kw); return d; }
static GetValuePercentConditionData MakePercent(FormKey av) { var d = new GetValuePercentConditionData(); d.FirstParameter.SetTo(av); return d; }
