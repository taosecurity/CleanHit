# Clean Hit

This mod lets you get a "clean hit" on a target by aiming at its noggin.\* Other mods offer similar features. I wanted a simpler version that does not interfere with other gameplay.

\*The noggin is the space between your ears. I run a family-friendly YouTube channel. I am careful with the language I use.

This is version 1.2.1, made for Starfield 1.16.244. It does not need SFSE.

## What it does

- **Who it affects.** Clean Hit affects non-essential NPCs and creatures within its range. The mod never affects characters that the game marks as essential. Companions and key story characters are two examples. The Limits section explains the range and the other exceptions.
- **How it works.** Clean Hit makes each hostile enemy vulnerable to your noggin hits. One shot to the noggin immediately eliminates a vulnerable enemy. An enemy becomes vulnerable when the mod first finds it hostile to you, or when it starts fighting you. It does not need to notice you first. In rare cases, such as an NPC that turns hostile without a fight, your first hit only marks it and your next hit counts.
- **When an enemy is not vulnerable.** Friendly and neutral NPCs are never vulnerable. The mod checks each enemy again on every hit. An enemy that surrenders is no longer vulnerable once it stops being hostile. Guards are no longer vulnerable after you pay your bounty, once they stop fighting and searching. An enemy stays vulnerable while it is still in combat with anyone, even someone other than you. It stops being vulnerable once that combat is over and it is no longer hostile to you.
- **Whose hits work.** Only the shots you take will eliminate a vulnerable enemy. Hits from companions and enemies can weaken a target's noggin. Once a companion or an enemy has broken the noggin of a target the mod is tracking, your next hit anywhere on the target eliminates it. EM weapons never eliminate an enemy with a noggin hit. They work the same as before. This mod will not make your character vulnerable to shots to their noggin.
- **XP and credit.** You get credit for eliminations as you would in the vanilla game.
- **Only Unseen Enemies.** This optional setting is off by default. When on, you have to remain unseen in order to take advantage of shots to the noggin. An enemy that has spotted you is no longer vulnerable. It stays that way until combat ends and it loses track of you. This setting rewards stealth. Many thanks go to yazdaann for this request.
- **Helmets Protect.** This optional setting is off by default. When on, NPCs with visible helmets are not vulnerable. The mod uses the same check that the game uses to decide whether to show a helmet. A helmet that the game hides gives no protection. The game hides helmets in breathable air, for example. Hats and caps never protect. Mods that hide NPC helmets in breathable areas work the same way. Many thanks go to GeekOnaLeash for this request.

## What it does not do

- Clean Hit has no menu and no items. It has three settings in Settings > Gameplay Options > Clean Hit. They are Show Debug Messages (PC only), Only Unseen Enemies and Helmets Protect. All three are off by default.
- Clean Hit does not change vanilla records. The plugin only adds its own records. It should not conflict with other mods.
- Clean Hit does not change factions, quests, companions or crime. It does not change how XP works anywhere else.

## Limits

- **Range.** NPCs and creatures become targets once they are within 200 m of you. Every 2 seconds, the mod checks the 40 closest ones. It adds any of them that are not targets yet. A target stays a target until it is about 300 m away. A target also stops being a target when it unloads or is eliminated.
- **Creatures and robots.** The mod is designed for human NPCs. It never affects robots. Robot races lack the human or creature keyword that the mod looks for. The mod only affects actors whose head condition the game tracks. For this reason, some creatures may not be affected.
- **Hostility checks.** Every 2 seconds the mod checks whether each marked enemy is still hostile, and it checks again at each of your hits. A non-EM hit on an enemy that the mod has not marked hostile yet only marks it, and your next hit can eliminate it. An enemy that was already hostile when the mod started tracking it can be eliminated by the shot that starts the fight. An enemy that is still searching for you also stays vulnerable until that search ends.
- **Only Unseen Enemies timing.** The mod reads each enemy's detection every 2 seconds. An enemy that spots you less than about 2 seconds before your shot may still be vulnerable. A single shot that lands within about a second of the enemy noticing you also counts as unseen, because that shot itself starts the fight. A second hit soon after it usually does not. It is not proven yet whether the stealth meter's CAUTION stage already counts as seen.
- **Helmets Protect details.** A spacesuit helmet protects only while it shows. A helmet from another mod protects only if it carries the game's spacesuit helmet keyword, as the game's own helmets do.

## Install

Download Clean Hit from [Nexus Mods](https://www.nexusmods.com/starfield/mods/18947). The same zip is attached to each release on this repo's [Releases](https://github.com/taosecurity/CleanHit/releases) page.

Install `CleanHit-1.2.1.zip` with Vortex, MO2 or another mod manager. You can also install it by hand. Copy `CleanHit.esm` and `CleanHit - Main.ba2` into your `Data` folder. Then enable `CleanHit.esm`. The plugin is a small master file. It does not use a full plugin slot. Load order does not matter.

To turn the mod off without uninstalling it, use the console. The console needs the quest's FormID. It cannot find a mod's quest by name. The FormID starts with `FE`. The plugin's 3-digit slot comes next. Vortex shows this slot in the Mod Index column of its Plugins tab, such as `FE 01A`. The FormID ends with `800`. For example, `stopquest FE01A800` turns the mod off. The command `startquest FE01A800` turns it back on.

## Adding to or removing from a save

- You can safely add Clean Hit to an existing save.
- You can safely remove Clean Hit. Disable or remove the plugin. The save keeps a little leftover script data, as it does with any scripted mod. This data is harmless.

## Requirements

Clean Hit needs only the base game file `Starfield.esm`. It does not need SFSE, Shattered Space or any other mod.

## Tested game version

Clean Hit was tested on Starfield 1.16.244 on Steam. Version 1.1.1 passed its in-game check on 2026-11-28. Version 1.2.0 passed its in-game check on 2026-11-29. The 1.2.0 check covered eliminations and Helmets Protect, including hidden helmets. The 1.2.0 timing fixes for Only Unseen Enemies have not been tested in game yet.

Version 1.2.1 was not tested in game. It only removes ten unused records and three unused scripts. It also rewords the plugin's description and two setting descriptions. A comparison with the tested 1.2.0 plugin and scripts showed no other change.

One case from version 1.1.1 has not been tested in game yet. A guard who forgives you after you pay a bounty should no longer be vulnerable. Please help test it if you get the chance. Save first, because this test gives you a bounty. Make the guards hostile. Pay the bounty when a guard talks to you. Wait at least 5 seconds until that guard has left combat and stopped searching. Then land a noggin hit on that guard. A guard that is still in combat or still searching stays vulnerable. Please tell me in the Nexus comments or in a GitHub issue whether the guard was eliminated. The Show Debug Messages (PC only) setting shows what Clean Hit decided. Those messages help a lot.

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

- `CleanHit: 1.2.1 running, debug messages false, only unseen false, helmets protect false` is logged when a game starts or loads. It means the mod is running. It ends with the state of the three settings (true or false). With debug messages on, it also shows on screen.
- `CleanHit: scan found <N> nearby, tracking <M>` is logged a couple of seconds later (on screen too with debug messages on). N is how many NPCs and creatures the mod found near you. If N stays 0 in a busy place, the mod isn't finding anyone. Please report it.
- `CleanHit: started` means the mod has just started in this save.
- `CleanHit: eliminated <target> with <weapon>` appears for each elimination by the mod's kill spell. The backup kill writes the "kill spell didn't kill" line below instead.
- `CleanHit: kill spell didn't kill ...` means the backup kill was used. That kill may not have given XP. Please include this line if you report a problem.
- `CleanHit: tracking <target> at <distance> m, hostile <true/false>` means the actor became a target. Only targets react to noggin hits. These lines go to the log only and never show on screen.
- `CleanHit: in combat with the player: <target>` means a tracked target that wasn't marked hostile yet entered combat with you, so the mod marked it. From then on, it is vulnerable. A target that was already hostile when the mod started tracking it shows `hostile true` on its tracking line instead, and it gets no "in combat" line.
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

Open **Settings > Gameplay Options > Clean Hit** and set **Only Unseen Enemies** to ENABLE. It is set to DISABLE by default. When on, you have to remain unseen in order to take advantage of shots to the noggin. Sneaking up on a camp still works. Once you have started a fight, the enemies in it are no longer vulnerable. The setting is saved with your game and takes effect at once.

### Helmets Protect

Open **Settings > Gameplay Options > Clean Hit** and set **Helmets Protect** to ENABLE. It is set to DISABLE by default. When on, NPCs with visible helmets are not vulnerable. You eliminate those enemies the normal way. A noggin hit that a helmet stopped still leaves the noggin weakened. If the helmet stops showing later, or you turn the setting off, your next hit eliminates that enemy. The setting is saved with your game and takes effect at once. It works together with Only Unseen Enemies. With both on, an enemy is vulnerable only if it has not seen you and shows no helmet.

### Debug messages

Open **Settings > Gameplay Options > Clean Hit** and set **Show Debug Messages (PC only)** to ENABLE. It is set to DISABLE by default. It takes effect at once, and the setting is saved with your game. On Xbox and PlayStation the mod works the same without any messages. Debug messages and the Papyrus log are PC only.

There is no console command for this. Use the setting.

While debug messages are on, hits, eliminations, "in combat" lines and scan counts also show on screen. Tracking lines stay in the log, so a crowd doesn't flood the screen. Each `CleanHit: tracking ...` line also shows the actor's race and head condition (current / base).

`CleanHit: hit event ...` is logged for every hit you land on a target, before any check. It is logged whether debug messages are on or off.

## Building from source

Players don't need this section, because the download already holds the built mod. It is for modders who want to build Clean Hit themselves or learn from it.

The source holds these parts.

- `Scripts/Source/CleanHit/` holds the two Papyrus scripts (`.psc`). They are all Clean Hit's own, and no Bethesda script source is included.
- `Builder/` is a small C# program that writes `CleanHit.esm` with [Mutagen](https://github.com/Mutagen-Modding/Mutagen) 0.54.4 and [BuildKit](https://github.com/taosecurity/BuildKit) 0.6.2 (from nuget.org). The plugin has no Creation Kit project, because the builder is the source of the plugin. `Builder/ids.lock.json` keeps every FormID where earlier versions put it. Version 1.2.1 removed ten unused records and did not reuse their FormIDs.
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

sf-mod-build compiles the scripts with the Creation Kit's Papyrus compiler, without `-release`, so the `Debug.Trace` log lines stay in. It then runs the builder, packs `CleanHit - Main.ba2` (and the Xbox archive in `creations-out/`) and writes `dist/CleanHit-1.2.1.zip`. The environment variables `SF_MOD_BUILD`, `SF_MOD_CHECK` and `STARFIELD_DIR` (listed at the top of `build.sh`) point it at other copies of the tools or the game. The version lives in `sfmod.json`.

Built against the Starfield.esm of Starfield 1.16.244, the plugin comes out byte for byte the same as the released one. A later game update can change the vanilla records the builder copies. The compiled scripts won't match the released `.pex` files byte for byte, because the compiler writes the build time and machine into them, so the BA2 differs too.

The YAML in `yaml/` was made with a fork of Spriggit, package `Spriggit.Yaml.Starfield` 0.41.1-taosecurity.4, which pins Mutagen 0.54.4 and keeps every NPC tint layer. That fork isn't published as a package. Official Spriggit 0.41.0 reads the same records, but it writes some magic effect fields under older names (`UnknownInt2` instead of `CastingSoundLevel`, for example). To regenerate the YAML, set `SPRIGGIT_CLI` to the path of `Spriggit.CLI.exe`. Then `build.sh` regenerates `yaml/` with `Spriggit.Yaml.Starfield` 0.41.0 (or the version in `SPRIGGIT_VERSION`). Spriggit needs the game's `Data` folder. If Starfield isn't in the default Steam folder, set `STARFIELD_DIR` too.

AI assistants can read [AGENTS.md](AGENTS.md).

## Source code

The source (Papyrus scripts, the plugin builder and a YAML copy of the records) is in this repo. The download on Nexus Mods holds only the built mod.

## License

The mod uses the MIT License (see `LICENSE`, which the zip carries as `LICENSE-CleanHit.txt`). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

- **SKK50** made [SKK Headshot Any Actor](https://www.nexusmods.com/starfield/mods/7124). That mod gave me the idea of using the head condition. Clean Hit is a separate, much smaller mod. I wrote it from scratch without any of that mod's scripts or records.
- The Mutagen team made **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** and **[Spriggit](https://github.com/Mutagen-Modding/Spriggit)**. Mutagen built the plugin. Spriggit keeps a readable copy of it.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/). The Creation Kit's Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** helped program and test the mod. Claude is Anthropic's AI model. I used it in [Claude Code](https://claude.com/claude-code).
