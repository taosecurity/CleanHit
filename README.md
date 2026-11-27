# Clean Hit

A shot to the head that breaks a hostile NPC's head takes them out. "What counts" below gives the exact rule. You get the normal kill XP, just as if your weapon had finished them.

This is version 1.0.1, made for Starfield 1.16.244. It doesn't need SFSE.

## What it does

- **Who it affects:** it affects non-essential NPCs and creatures within the mod's range of you. Characters the game marks essential (companions and key story NPCs, for example) are never affected.
- **What counts:** a target counts once the mod has marked it hostile to you. The mod marks it when it starts tracking a target that's already hostile to you (so an enemy that hasn't noticed you yet counts), when the target enters combat with you, or when you land a non-EM hit on it while it's hostile. Once it's marked, your hit takes it out if its head is broken when the hit lands, whatever broke it and wherever the hit lands. Heads are made very fragile, so one head shot usually does it.
- **What never counts:** your hit on a target the mod hasn't marked hostile never counts, so a surprise headshot on a friendly or neutral NPC doesn't take them out. EM hits never count, so EM weapons stay non-lethal. Hits from companions and enemies never take anyone out: they can break a target's head, but the takedown waits for your hit. Nothing changes for headshots against you.
- **XP and credit:** the elimination is done with damage from you, so the game treats it as your kill. You get the usual kill XP, and quest objectives, bounties and kill counts that track kills see it as yours.

## What it doesn't do

- It has no menu and no items. Its one setting, Show Debug Messages (PC only), is in Settings > Gameplay Options > Clean Hit (see Debug messages below).
- It doesn't change vanilla records. The plugin only adds its own records, so it shouldn't conflict with other mods.
- It doesn't change factions, quests, companions or crime, and it doesn't change how kill XP works anywhere else.

## Install

Download Clean Hit from [Nexus Mods](https://www.nexusmods.com/starfield/mods/18947). The same zip is attached to each release on this repo's [Releases](https://github.com/taosecurity/CleanHit/releases) page.

Install `CleanHit-1.0.1.zip` with Vortex, or copy `CleanHit.esm` and `CleanHit - Main.ba2` into your `Data` folder. Then enable `CleanHit.esm`.

The plugin is a small (light) master, so it doesn't use a full plugin slot.

## Uninstall

Disable or remove the plugin. The effects come from the mod's quest, so they go away when the plugin is gone. As with any scripted mod, the save keeps a small amount of leftover script data. That's harmless.

To turn it off without uninstalling, use the console with the quest's FormID, not its name: Starfield's console doesn't find a mod's quest by name. The FormID is `FE`, then the plugin's 3-digit slot (Vortex's Plugins tab, "Mod Index" column, for example `FE 01A`), then `800`. Example: `stopquest FE01A800`, and `startquest FE01A800` to turn it back on.

## Limits

- **Range:** NPCs and creatures become fragile once they're within 200 m of you. Every 2 seconds the mod looks at the 40 closest and adds any that aren't targets yet, so one that walks into range is usually picked up within about 2 seconds. A target stays fragile until it's about 300 m away, unloads or dies. (0.1.6's cloak spell missed NPCs near the player, and 0.1.7's search found no one at all. 0.1.9 lets the game pick them the way vanilla quests do.)
- **Creatures and robots:** the mod is aimed at human NPCs. Robots are never affected, because their races don't carry the human or creature keyword the mod looks for. It only affects actors whose head condition the game tracks, so some creatures may not be affected either.
- **Staying hostile:** a target the mod has marked hostile stays marked while it's near you, even if it surrenders or turns friendly again (after you pay a bounty, for example), so the rule in What counts still applies to it.

## Troubleshooting

To turn on Starfield's Papyrus logging, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini`, then restart the game:

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. Files ending `.1` and higher are older sessions.

Clean Hit's lines start with `CleanHit:`:
- `CleanHit: 1.0.1 running, debug messages false` is logged when a game starts or loads. It means the mod is running. With debug messages on, it also shows on screen.
- `CleanHit: scan found <N> nearby, tracking <M>` is logged a couple of seconds later (on screen too with debug messages on). N is how many NPCs and creatures the mod found near you. If N stays 0 in a busy place, the mod isn't finding anyone: please report it.
- `CleanHit: started` means the mod has just started in this save.
- `CleanHit: eliminated <target> with <weapon>` appears for each elimination by the mod's kill spell. The backup kill writes the "kill spell didn't kill" line below instead.
- `CleanHit: kill spell didn't kill ...` means the backup kill was used. That kill may not have given XP. Please include this line if you report a problem.
- `CleanHit: tracking <target> at <distance> m, hostile <true/false>` means the actor became a target. Only targets react to head hits. These lines go to the log only, never on screen.
- `CleanHit: in combat with the player: <target>` means a tracked target that wasn't marked hostile yet entered combat with you, so the mod marked it; from then on the rule in What counts applies to it. A target that was already hostile when the mod started tracking it shows `hostile true` on its tracking line instead, and gets no "in combat" line.
- `CleanHit: player hit ... wasn't hostile before this hit, no takedown` means the mod hadn't marked the target hostile before this hit, so this hit didn't count.

### Debug messages

Open **Settings > Gameplay Options > Clean Hit** and set **Show Debug Messages (PC only)** to ENABLE (DISABLE by default). It takes effect at once, and the setting is saved with your game. If you used the Clean Hit Debug Toggle item from 0.1.8 to 0.1.10, it is removed the next time you load. On Xbox and PlayStation the mod works the same, but debug messages and the Papyrus log are PC only: the consoles can't show them.

(The console can't do this. `cqf CleanHit_Quest SetDebug 1` answers "Item 'CleanHit_Quest' not found" because Starfield's console doesn't find a mod's quest by name.) While debug messages are on:
- hits, eliminations, "in combat" lines and scan counts also show on screen (tracking lines stay in the log, so a crowd doesn't flood the screen);
- each `CleanHit: tracking ...` line also shows the actor's race and head condition (current / base).

`CleanHit: hit event ...` is logged for every hit you land on a target, before any check, whether debug messages are on or off.

## Building from source

Players don't need this section: the download already holds the built mod. It is for modders who want to build Clean Hit themselves or learn from it.

What's in the source:

- `Scripts/Source/CleanHit/` holds the five Papyrus scripts (`.psc`). They are all Clean Hit's own; no Bethesda script source is included.
- `Builder/` is a small C# program that writes `CleanHit.esm` with [Mutagen](https://github.com/Mutagen-Modding/Mutagen) 0.54.4 and [BuildKit](https://github.com/taosecurity/BuildKit) 0.6.2 (from nuget.org). The plugin has no Creation Kit project: the builder is the source of the plugin. `Builder/ids.lock.json` keeps every FormID where 0.1.11 put it, the same as in 1.0.0 and 1.0.1.
- `yaml/` is a readable copy of the plugin's records, made from the built plugin by [Spriggit](https://github.com/Mutagen-Modding/Spriggit). It is generated, so don't edit it: change the builder instead. It isn't used by the build.
- `sfmod.json` is the project file for sf-mod-build, and `build.sh` runs the build.

What you need:

- You need Windows, and Starfield on Steam with the **Starfield Creation Kit** installed (Steam Library > Tools). The Creation Kit installs the Papyrus compiler, Archive2 and the game's script sources that the build uses.
- You need the **.NET 9 SDK**.
- You need [sf-mod-build](https://github.com/taosecurity/sf-mod-build/releases) 0.5.1 or later on PATH.
- [sf-mod-check](https://github.com/taosecurity/sf-mod-check/releases) on PATH is optional. It checks the zip and runs BuildKit's gap check.
- You need Git Bash to run `build.sh`.

To build, run this in Git Bash in the repo's folder:

```
./build.sh
```

sf-mod-build compiles the scripts with the Creation Kit's Papyrus compiler, without `-release`, so the `Debug.Trace` log lines stay in. It then runs the builder, packs `CleanHit - Main.ba2` (and the Xbox archive in `creations-out/`) and writes `dist/CleanHit-1.0.1.zip`. The environment variables `SF_MOD_BUILD`, `SF_MOD_CHECK` and `STARFIELD_DIR` (listed at the top of `build.sh`) point it at other copies of the tools or the game. The version lives in `sfmod.json`.

Built against the Starfield.esm of Starfield 1.16.244, the plugin comes out byte for byte the same as the released one (a later game update can change the vanilla records the builder copies). The compiled scripts won't match the released `.pex` files byte for byte, because the compiler writes the build time and machine into them, so the BA2 differs too.

The YAML in `yaml/` was made with a fork of Spriggit, package `Spriggit.Yaml.Starfield` 0.41.1-taosecurity.4, which pins Mutagen 0.54.4 and keeps every NPC tint layer. That fork isn't published as a package. Official Spriggit 0.41.0 reads the same records, but it writes some magic effect fields under older names (`UnknownInt2` instead of `CastingSoundLevel`, for example). To regenerate the YAML, set `SPRIGGIT_CLI` to the path of `Spriggit.CLI.exe` and `build.sh` regenerates `yaml/` with `Spriggit.Yaml.Starfield` 0.41.0 (or the version in `SPRIGGIT_VERSION`). Spriggit needs the game's `Data` folder: if Starfield isn't in the default Steam folder, set `STARFIELD_DIR` too.

For AI assistants: see [AGENTS.md](AGENTS.md).

## Credits

The idea of using head condition comes from SKK50's SKK Headshot Any Actor. Clean Hit is a separate, much smaller mod written from scratch, with none of that mod's scripts or records.

## License

Clean Hit is released under the MIT License (see `LICENSE`; the zip carries it as `LICENSE-CleanHit.txt`). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.
