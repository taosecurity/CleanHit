# Clean Hit

This mod makes it possible to get a "clean hit" on a target by aiming at their noggin. There are other mods that provide similar functionality, but I wanted a simpler version that did not interfere with other gameplay.

This is version 1.2.0, made for Starfield 1.16.244. It doesn't need SFSE.

## What it does

- **Who it affects:** it affects non-essential NPCs and creatures within the mod's range of you. Characters the game marks essential (companions and key story NPCs, for example) are never affected.
- **What counts:** a target counts once the mod has marked it hostile to you. The mod marks it when it starts tracking a target that's already hostile to you (so an enemy that hasn't noticed you yet counts), when the target enters combat with you, or when you land a non-EM hit on it while it's hostile. Once the mod has detected an enemy noggin, the code makes it fragile. Your shot to the noggin will eliminate the target.
- **What never counts:** your hit on a target the mod hasn't marked hostile never counts, so a surprise noggin shot on a friendly or neutral NPC doesn't take them out. Hostility is checked again on each hit. A target that surrenders, or guards who forgive you after you pay a bounty, are no longer taken out by a noggin shot once they have stopped fighting. A marked target that is still in any fight, even one with someone else, stays marked until that fight is over. EM hits never count, so EM weapons stay non-lethal. Hits from companions and enemies never take anyone out. They can damage a target's noggin, but the takedown waits for your hit. Nothing changes for noggin shots against you.
- **XP and credit:** the game treats each elimination as your kill. You get the usual kill XP, and quest objectives, bounties and kill counts see it as yours.
- **Only Unseen Enemies (optional):** this is a second setting, off by default. When it is on, a shot to the noggin takes out an enemy only while that enemy hasn't spotted you. It works for each enemy separately. Once an enemy has spotted you or is fighting you, Clean Hit leaves that enemy alone until the fight is over and it has lost track of you. This is a gameplay feature that encourages stealth. Thanks yazdaann for the request.
- **Helmets Protect (optional):** this is a third setting, off by default. When it is on, a shot to the noggin doesn't take out an enemy whose spacesuit helmet you can see. A helmet the game hides (in breathable air, for example) doesn't protect, and hats and caps never do. Thanks GeekOnaLeash for the request.

## What it doesn't do

- It has no menu and no items. Its three settings, Show Debug Messages (PC only), Only Unseen Enemies and Helmets Protect, are in Settings > Gameplay Options > Clean Hit, and all three are disabled by default.
- It doesn't change vanilla records. The plugin only adds its own records, so it shouldn't conflict with other mods.
- It doesn't change factions, quests, companions or crime, and it doesn't change how kill XP works anywhere else.

## Limits

- **Range:** NPCs and creatures become targets once they're within 200 m of you. Every 2 seconds the mod looks at the 40 closest and adds any that aren't targets yet, and a target stays one until it's about 300 m away, unloads or dies.
- **Creatures and robots:** the mod is aimed at human NPCs. Robots are never affected, because their races don't carry the human or creature keyword the mod looks for. It only affects actors whose head condition the game tracks, so some creatures may not be affected either.
- **Hostility checks:** the mod checks whether each marked target is still hostile to you every 2 seconds and again at each of your hits. If your shot starts a new fight, that shot never counts. Your next hit can. A marked target that is in any fight, even one with someone else, or that is still searching for you, stays marked until that fight is over. So a guard who forgives you while it is still fighting a creature can still be taken out until it calms down.
- **Only Unseen Enemies:** the mod reads each enemy's detection every 2 seconds, so an enemy that spots you less than about 2 seconds before your shot may still count. A single shot that lands within about a second of the enemy noticing you counts as unseen, because the takedown shot itself starts the fight. A second hit soon after it usually doesn't count. It isn't proven yet whether the stealth meter's CAUTION stage already counts as seen.
- **Helmets Protect:** the mod asks the game the same question the game asks before it draws a helmet. A spacesuit helmet counts only while it shows. The game hides helmets in breathable places for NPCs that are set up that way, and mods that hide NPC helmets in breathable areas work the same way. An enemy whose helmet is hidden is not protected. A helmet from another mod counts only if it carries the game's spacesuit helmet keyword, as the game's own helmets do.

## Install

Download Clean Hit from [Nexus Mods](https://www.nexusmods.com/starfield/mods/18947). The same zip is attached to each release on this repo's [Releases](https://github.com/taosecurity/CleanHit/releases) page.

Install `CleanHit-1.2.0.zip` with Vortex, MO2 or another mod manager. You can also install it by hand. Copy `CleanHit.esm` and `CleanHit - Main.ba2` into your `Data` folder and enable `CleanHit.esm`. It's a small (light) master, so it doesn't use a full plugin slot. Load order doesn't matter.

To turn it off without uninstalling, use the console with the quest's FormID, not its name. Starfield's console doesn't find a mod's quest by name. The FormID is `FE`, then the plugin's 3-digit slot (Vortex's Plugins tab, "Mod Index" column, for example `FE 01A`), then `800`. For example, `stopquest FE01A800` turns it off and `startquest FE01A800` turns it back on.

## Adding to or removing from a save

- **Adding:** it's safe to add to an existing save.
- **Removing:** it's safe to remove. Disable or remove the plugin. As with any scripted mod, the save keeps a little leftover script data, which is harmless.

## Requirements

Clean Hit has no requirements beyond the base game. It needs only `Starfield.esm`, and it doesn't need SFSE, Shattered Space or any other mod.

## Tested game version

It was tested on Starfield 1.16.244 (Steam). Version 1.1.1 passed its own in-game check on 2026-11-28, and version 1.2.0 passed its own on 2026-11-29. The 1.2.0 check covered takedowns and Helmets Protect, with hidden helmets included. The 1.2.0 timing fixes for Only Unseen Enemies haven't been tested in game yet.

Of the behavior added in 1.1.1, only one case hasn't been tested in game yet. A guard who forgives you after you pay a bounty should no longer be taken out by a noggin shot. If you get the chance, please help test it. Get the guards to turn hostile, pay the bounty when a guard talks to you, wait until that guard has stopped fighting and searching (about 5 seconds or more), and then land a noggin shot on that guard. A guard that is still fighting or searching stays marked, so it can still be taken out. Save first, because this gives you a bounty. Let me know in the Nexus comments or in a GitHub issue whether the guard was taken out. If you turn on Show Debug Messages (PC only), the on-screen messages show what Clean Hit decided, which helps a lot.

One question is also still open. It isn't proven yet whether the stealth meter's CAUTION stage already counts as seen by Only Unseen Enemies.

## Troubleshooting

To turn on Starfield's Papyrus logging, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini`, then restart the game.

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. Files ending `.1` and higher are older sessions.

Clean Hit's lines start with `CleanHit:`. Please include these lines if you report a problem. The lines you may see are listed below.

- `CleanHit: 1.2.0 running, debug messages false, only unseen false, helmets protect false` is logged when a game starts or loads. It means the mod is running. It ends with the state of the three settings (true or false). With debug messages on, it also shows on screen.
- `CleanHit: scan found <N> nearby, tracking <M>` is logged a couple of seconds later (on screen too with debug messages on). N is how many NPCs and creatures the mod found near you. If N stays 0 in a busy place, the mod isn't finding anyone. Please report it.
- `CleanHit: started` means the mod has just started in this save.
- `CleanHit: eliminated <target> with <weapon>` appears for each elimination by the mod's kill spell. The backup kill writes the "kill spell didn't kill" line below instead.
- `CleanHit: kill spell didn't kill ...` means the backup kill was used. That kill may not have given XP. Please include this line if you report a problem.
- `CleanHit: tracking <target> at <distance> m, hostile <true/false>` means the actor became a target. Only targets react to noggin hits. These lines go to the log only and never show on screen.
- `CleanHit: in combat with the player: <target>` means a tracked target that wasn't marked hostile yet entered combat with you, so the mod marked it. From then on, the rule in "What counts" applies to it. A target that was already hostile when the mod started tracking it shows `hostile true` on its tracking line instead, and it gets no "in combat" line.
- `CleanHit: player hit ... wasn't hostile before this hit, no takedown` means the mod hadn't marked the target hostile before this hit, so this hit didn't count.
- `CleanHit: player hit ... not hostile any more, no takedown` means the target was marked hostile earlier, but it wasn't hostile when this hit landed. It may have surrendered, or guards may have forgiven you after you paid a bounty. The mod dropped the mark, and this hit didn't count.
- `CleanHit: <target> isn't hostile any more, mark dropped` means a scan found that a marked target isn't hostile to you now, so the mod dropped its mark. This line goes to the log only.
- `CleanHit: player hit <target> with <weapon>: it had seen you (only unseen enemies), no takedown` means Only Unseen Enemies is on and that enemy had already spotted you or was fighting you, so this hit didn't count. It also shows on screen with debug messages on.
- `CleanHit: <target> has seen you` means a scan found that the enemy detects you or is fighting you. `CleanHit: <target> has seen you (in combat)` means it entered combat with you. Both go to the log only.
- `CleanHit: <target> calmed down, unseen again` means the enemy no longer detects you and its fight with you has ended, so it counts again. This line goes to the log only.
- The three lines about seeing you and calming down are written whether or not Only Unseen Enemies is on. They show what the mod saw even with the option off.
- `CleanHit: player hit <target> with <weapon>: its helmet is on (helmets protect), no takedown` means Helmets Protect is on and that enemy's spacesuit helmet was showing, so this hit didn't count. It also shows on screen with debug messages on.
- With Helmets Protect on, the `CleanHit: player hit ..., head condition N` line ends with `, no helmet showing`. The enemy wore no spacesuit helmet, or the game was hiding it.
- With debug messages on, each `CleanHit: tracking ...` line ends with `helmet showing true` or `helmet showing false`.

### Only Unseen Enemies

Open **Settings > Gameplay Options > Clean Hit** and set **Only Unseen Enemies** to ENABLE (DISABLE by default). With it on, a noggin shot takes out an enemy only while that enemy hasn't spotted you. Sneaking up on a camp still works. Once you have started a fight, the noggin shots don't take out the enemies in it. The setting is saved with your game and takes effect at once.

### Helmets Protect

Open **Settings > Gameplay Options > Clean Hit** and set **Helmets Protect** to ENABLE (DISABLE by default). With it on, no hit takes out an enemy while its spacesuit helmet shows, so you take that enemy down the normal way. A refused noggin shot still leaves its head broken, as without the option. If its helmet stops showing later (it walks into breathable air, for example), or you turn the option off, your next hit takes it out. The setting is saved with your game and takes effect at once. It works together with Only Unseen Enemies: with both on, a takedown needs an enemy that hasn't seen you and shows no helmet.

### Debug messages

Open **Settings > Gameplay Options > Clean Hit** and set **Show Debug Messages (PC only)** to ENABLE (DISABLE by default). It takes effect at once, and the setting is saved with your game. On Xbox and PlayStation the mod works the same. Debug messages and the Papyrus log are PC only, because the consoles can't show them.

The console can't do this. The command `cqf CleanHit_Quest SetDebug 1` answers "Item 'CleanHit_Quest' not found", because Starfield's console doesn't find a mod's quest by name.

While debug messages are on, hits, eliminations, "in combat" lines and scan counts also show on screen. Tracking lines stay in the log, so a crowd doesn't flood the screen. Each `CleanHit: tracking ...` line also shows the actor's race and head condition (current / base).

`CleanHit: hit event ...` is logged for every hit you land on a target, before any check. It is logged whether debug messages are on or off.

## Building from source

Players don't need this section, because the download already holds the built mod. It is for modders who want to build Clean Hit themselves or learn from it.

The source holds these parts.

- `Scripts/Source/CleanHit/` holds the five Papyrus scripts (`.psc`). They are all Clean Hit's own, and no Bethesda script source is included.
- `Builder/` is a small C# program that writes `CleanHit.esm` with [Mutagen](https://github.com/Mutagen-Modding/Mutagen) 0.54.4 and [BuildKit](https://github.com/taosecurity/BuildKit) 0.6.2 (from nuget.org). The plugin has no Creation Kit project, because the builder is the source of the plugin. `Builder/ids.lock.json` keeps every FormID where 0.1.11 put it, the same as in 1.0.0, 1.0.1 and 1.0.2. The records for the Only Unseen Enemies option, new in 1.1.1, and the Helmets Protect option, new in 1.2.0, come after them.
- `yaml/` is a readable copy of the plugin's records, made from the built plugin by [Spriggit](https://github.com/Mutagen-Modding/Spriggit). It is generated, so don't edit it. Change the builder instead. It isn't used by the build.
- `sfmod.json` is the project file for sf-mod-build, and `build.sh` runs the build.

You need the following.

- You need Windows, and Starfield on Steam with the **Starfield Creation Kit** installed (Steam Library > Tools). The Creation Kit installs the Papyrus compiler, Archive2 and the game's script sources that the build uses.
- You need the **.NET 9 SDK**.
- You need [sf-mod-build](https://github.com/taosecurity/sf-mod-build/releases) 0.5.1 or later on PATH.
- [sf-mod-check](https://github.com/taosecurity/sf-mod-check/releases) on PATH is optional. It checks the zip and runs BuildKit's gap check.
- You need Git Bash to run `build.sh`.

To build, run this in Git Bash in the repo's folder.

```
./build.sh
```

sf-mod-build compiles the scripts with the Creation Kit's Papyrus compiler, without `-release`, so the `Debug.Trace` log lines stay in. It then runs the builder, packs `CleanHit - Main.ba2` (and the Xbox archive in `creations-out/`) and writes `dist/CleanHit-1.2.0.zip`. The environment variables `SF_MOD_BUILD`, `SF_MOD_CHECK` and `STARFIELD_DIR` (listed at the top of `build.sh`) point it at other copies of the tools or the game. The version lives in `sfmod.json`.

Built against the Starfield.esm of Starfield 1.16.244, the plugin comes out byte for byte the same as the released one. A later game update can change the vanilla records the builder copies. The compiled scripts won't match the released `.pex` files byte for byte, because the compiler writes the build time and machine into them, so the BA2 differs too.

The YAML in `yaml/` was made with a fork of Spriggit, package `Spriggit.Yaml.Starfield` 0.41.1-taosecurity.4, which pins Mutagen 0.54.4 and keeps every NPC tint layer. That fork isn't published as a package. Official Spriggit 0.41.0 reads the same records, but it writes some magic effect fields under older names (`UnknownInt2` instead of `CastingSoundLevel`, for example). To regenerate the YAML, set `SPRIGGIT_CLI` to the path of `Spriggit.CLI.exe`. Then `build.sh` regenerates `yaml/` with `Spriggit.Yaml.Starfield` 0.41.0 (or the version in `SPRIGGIT_VERSION`). Spriggit needs the game's `Data` folder. If Starfield isn't in the default Steam folder, set `STARFIELD_DIR` too.

AI assistants can read [AGENTS.md](AGENTS.md).

## Source code

The source (Papyrus scripts, the plugin builder and a YAML copy of the records) is in this repo. The download on Nexus Mods holds only the built mod.

## License

The mod uses the MIT License (see `LICENSE`, which the zip carries as `LICENSE-CleanHit.txt`). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

- **SKK50** made [SKK Headshot Any Actor](https://www.nexusmods.com/starfield/mods/7124), which gave the idea of using the head condition. Clean Hit is a separate, much smaller mod written from scratch, with none of that mod's scripts or records.
- The Mutagen team's **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** was used to build the plugin, and **[Spriggit](https://github.com/Mutagen-Modding/Spriggit)** to keep a readable copy of it.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.
