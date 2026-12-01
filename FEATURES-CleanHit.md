# Clean Hit

Version: 1.2.1
Category: Gameplay
Also fits: Weapons
Why: It changes how fights play out by letting one shot to the noggin eliminate an enemy, without adding any weapons or items.

## Short description

One shot to the noggin eliminates a hostile enemy. You get the usual XP. Only your own shots work, and essential characters are never affected. EM weapons work the same as before. The mod changes no vanilla records and does not need SFSE.

## Full description

This mod lets you get a "clean hit" on a target by aiming at its noggin.\* Other mods offer similar features. I wanted a simpler version that does not interfere with other gameplay.

\*The noggin is the space between your ears. I run a family-friendly YouTube channel. I am careful with the language I use.

### What it does

- **Who it affects.** Clean Hit affects non-essential NPCs and creatures within its range. The mod never affects characters that the game marks as essential. Companions and key story characters are two examples. The Limits section explains the range and the other exceptions.
- **How it works.** Clean Hit makes each hostile enemy vulnerable to your noggin hits. One shot to the noggin immediately eliminates a vulnerable enemy. An enemy becomes vulnerable when the mod first finds it hostile to you, or when it starts fighting you. It does not need to notice you first. In rare cases, such as an NPC that turns hostile without a fight, your first hit only marks it and your next hit counts.
- **When an enemy is not vulnerable.** Friendly and neutral NPCs are never vulnerable. The mod checks each enemy again on every hit. An enemy that surrenders is no longer vulnerable once it stops being hostile. Guards are no longer vulnerable after you pay your bounty, once they stop fighting and searching. An enemy stays vulnerable while it is still in combat with anyone, even someone other than you. It stops being vulnerable once that combat is over and it is no longer hostile to you.
- **Whose hits work.** Only the shots you take will eliminate a vulnerable enemy. Hits from companions and enemies can weaken a target's noggin. Once a companion or an enemy has broken the noggin of a target the mod is tracking, your next hit anywhere on the target eliminates it. EM weapons never eliminate an enemy with a noggin hit. They work the same as before. This mod will not make your character vulnerable to shots to their noggin.
- **XP and credit.** You get credit for eliminations as you would in the vanilla game.
- **Only Unseen Enemies.** This optional setting is off by default. When on, you have to remain unseen in order to take advantage of shots to the noggin. An enemy that has spotted you is no longer vulnerable. It stays that way until combat ends and it loses track of you. This setting rewards stealth. Many thanks go to yazdaann for this request.
- **Helmets Protect.** This optional setting is off by default. When on, NPCs with visible helmets are not vulnerable. The mod uses the same check that the game uses to decide whether to show a helmet. A helmet that the game hides gives no protection. The game hides helmets in breathable air, for example. Hats and caps never protect. Mods that hide NPC helmets in breathable areas work the same way. Many thanks go to GeekOnaLeash for this request.

### What it does not do

- Clean Hit has no menu and no items. It has three settings in Settings > Gameplay Options > Clean Hit. They are Show Debug Messages (PC only), Only Unseen Enemies and Helmets Protect. All three are off by default.
- Clean Hit does not change vanilla records. The plugin only adds its own records. It should not conflict with other mods.
- Clean Hit does not change factions, quests, companions or crime. It does not change how XP works anywhere else.

### Limits

- **Range.** NPCs and creatures become targets once they are within 200 m of you. Every 2 seconds, the mod checks the 40 closest ones. It adds any of them that are not targets yet. A target stays a target until it is about 300 m away. A target also stops being a target when it unloads or is eliminated.
- **Creatures and robots.** The mod is designed for human NPCs. It never affects robots. Robot races lack the human or creature keyword that the mod looks for. The mod only affects actors whose head condition the game tracks. For this reason, some creatures may not be affected.
- **Hostility checks.** Every 2 seconds the mod checks whether each marked enemy is still hostile, and it checks again at each of your hits. A non-EM hit on an enemy that the mod has not marked hostile yet only marks it, and your next hit can eliminate it. An enemy that was already hostile when the mod started tracking it can be eliminated by the shot that starts the fight. An enemy that is still searching for you also stays vulnerable until that search ends.
- **Only Unseen Enemies timing.** The mod reads each enemy's detection every 2 seconds. An enemy that spots you less than about 2 seconds before your shot may still be vulnerable. A single shot that lands within about a second of the enemy noticing you also counts as unseen, because that shot itself starts the fight. A second hit soon after it usually does not. It is not proven yet whether the stealth meter's CAUTION stage already counts as seen.
- **Helmets Protect details.** A spacesuit helmet protects only while it shows. A helmet from another mod protects only if it carries the game's spacesuit helmet keyword, as the game's own helmets do. A noggin hit that a helmet stopped still leaves the noggin weakened. If the helmet stops showing later, or you turn the setting off, your next hit eliminates that enemy.

### Install

Install `CleanHit-1.2.1.zip` with Vortex, MO2 or another mod manager. You can also install it by hand. Copy `CleanHit.esm` and `CleanHit - Main.ba2` into your `Data` folder. Then enable `CleanHit.esm`. The plugin is a small master file. It does not use a full plugin slot. Load order does not matter.

To turn the mod off without uninstalling it, use the console. The console needs the quest's FormID. It cannot find a mod's quest by name. The FormID starts with `FE`. The plugin's 3-digit slot comes next. Vortex shows this slot in the Mod Index column of its Plugins tab, such as `FE 01A`. The FormID ends with `800`. For example, `stopquest FE01A800` turns the mod off. The command `startquest FE01A800` turns it back on.

### Adding to or removing from a save

- You can safely add Clean Hit to an existing save.
- You can safely remove Clean Hit. Disable or remove the plugin. The save keeps a little leftover script data, as it does with any scripted mod. This data is harmless.

### Debug messages and logging

The Show Debug Messages (PC only) setting shows hits, eliminations and scan counts on screen. Set it to ENABLE in Settings > Gameplay Options > Clean Hit. It is set to DISABLE by default. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini`. Then restart the game.

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is in `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. Clean Hit's lines start with "CleanHit:". The line "CleanHit: 1.2.1 running" means the mod is running. Please include these lines if you report a problem.

## Requirements

Clean Hit needs only the base game file `Starfield.esm`. It does not need SFSE, Shattered Space or any other mod.

## Tested game version

Clean Hit was tested on Starfield 1.16.244 on Steam. Version 1.1.1 passed its in-game check on 2026-11-28. Version 1.2.0 passed its in-game check on 2026-11-29. The 1.2.0 check covered eliminations and Helmets Protect, including hidden helmets. The 1.2.0 timing fixes for Only Unseen Enemies have not been tested in game yet.

Version 1.2.1 was not tested in game. It only removes ten unused records and three unused scripts. It also rewords the plugin's description and two setting descriptions. A comparison with the tested 1.2.0 plugin and scripts showed no other change.

One case from version 1.1.1 has not been tested in game yet. A guard who forgives you after you pay a bounty should no longer be vulnerable. Please help test it if you get the chance. Save first, because this test gives you a bounty. Make the guards hostile. Pay the bounty when a guard talks to you. Wait at least 5 seconds until that guard has left combat and stopped searching. Then land a noggin hit on that guard. A guard that is still in combat or still searching stays vulnerable. Please tell me in the comments whether the guard was eliminated. The Show Debug Messages (PC only) setting shows what Clean Hit decided. Those messages help a lot.

## Source code

The source code is on GitHub at https://github.com/taosecurity/CleanHit. It includes the Papyrus scripts, the plugin builder and a YAML copy of the records. The download holds only the built mod.

## License

Clean Hit uses the MIT License. The zip includes it as `LICENSE-CleanHit.txt`. You may use, change and share the mod, including in your own mods. You must keep the copyright notice.

## Credits and thank yous

- **SKK50** made [SKK Headshot Any Actor](https://www.nexusmods.com/starfield/mods/7124). That mod gave me the idea of using the head condition. Clean Hit is a separate, much smaller mod. I wrote it from scratch without any of that mod's scripts or records.
- The Mutagen team made **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** and **[Spriggit](https://github.com/Mutagen-Modding/Spriggit)**. Mutagen built the plugin. Spriggit keeps a readable copy of it.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/). The Creation Kit's Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** helped program and test the mod. Claude is Anthropic's AI model. I used it in [Claude Code](https://claude.com/claude-code).
