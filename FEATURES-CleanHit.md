# Clean Hit

Version: 1.2.0
Category: Gameplay
Also fits: Weapons
Why: It changes how fights play out by letting a noggin shot take out an enemy, without adding any weapons or items.

## Short description

A shot to the noggin takes out a hostile NPC, and you still get the normal kill XP. Only your shots count, only enemies already hostile to you are affected, essential NPCs are never touched, and EM weapons stay non-lethal. The mod edits no vanilla records and doesn't need SFSE.

## Full description

This mod makes it possible to get a "clean hit" on a target by aiming at their noggin. There are other mods that provide similar functionality, but I wanted a simpler version that did not interfere with other gameplay.

### What it does

- **Who it affects:** it affects non-essential NPCs and creatures within the mod's range of you. Characters the game marks essential (companions and key story NPCs, for example) are never affected.
- **What counts:** a target counts once the mod has marked it hostile to you. The mod marks it when it starts tracking a target that's already hostile to you (so an enemy that hasn't noticed you yet counts), when the target enters combat with you, or when you land a non-EM hit on it while it's hostile. Once the mod has detected an enemy noggin, the code makes it fragile. Your shot to the noggin will eliminate the target.
- **What never counts:** your hit on a target the mod hasn't marked hostile never counts, so a surprise noggin shot on a friendly or neutral NPC doesn't take them out. Hostility is checked again on each hit. A target that surrenders, or guards who forgive you after you pay a bounty, are no longer taken out by a noggin shot once they have stopped fighting. A marked target that is still in any fight, even one with someone else, stays marked until that fight is over. EM hits never count, so EM weapons stay non-lethal. Hits from companions and enemies never take anyone out. They can damage a target's noggin, but the takedown waits for your hit. Nothing changes for noggin shots against you.
- **XP and credit:** the game treats each elimination as your kill. You get the usual kill XP, and quest objectives, bounties and kill counts see it as yours.
- **Only Unseen Enemies (optional):** this is a second setting, off by default. When it is on, a shot to the noggin takes out an enemy only while that enemy hasn't spotted you. It works for each enemy separately. Once an enemy has spotted you or is fighting you, Clean Hit leaves that enemy alone until the fight is over and it has lost track of you. This is a gameplay feature that encourages stealth. Thanks yazdaann for the request.
- **Helmets Protect (optional):** this is a third setting, off by default. When it is on, a shot to the noggin doesn't take out an enemy whose spacesuit helmet you can see. A helmet the game hides (in breathable air, for example) doesn't protect, and hats and caps never do. Thanks GeekOnaLeash for the request.

### What it doesn't do

- It has no menu and no items. Its three settings, Show Debug Messages (PC only), Only Unseen Enemies and Helmets Protect, are in Settings > Gameplay Options > Clean Hit, and all three are disabled by default.
- It doesn't change vanilla records. The plugin only adds its own records, so it shouldn't conflict with other mods.
- It doesn't change factions, quests, companions or crime, and it doesn't change how kill XP works anywhere else.

### Limits

- **Range:** NPCs and creatures become targets once they're within 200 m of you. Every 2 seconds the mod looks at the 40 closest and adds any that aren't targets yet, and a target stays one until it's about 300 m away, unloads or dies.
- **Creatures and robots:** the mod is aimed at human NPCs. Robots are never affected, because their races don't carry the human or creature keyword the mod looks for. It only affects actors whose head condition the game tracks, so some creatures may not be affected either.
- **Helmets Protect:** a spacesuit helmet counts only while it shows. An enemy whose helmet the game hides in a breathable place (or a mod that hides NPC helmets there) is not protected. A helmet from another mod counts only if it carries the game's spacesuit helmet keyword, as the game's own helmets do. A noggin shot that a showing helmet stopped still leaves the head broken, as without the option. If the helmet stops showing later (the enemy walks into breathable air, for example), or you turn the option off, your next hit takes it out, unless Only Unseen Enemies is also on and the enemy has seen you.

### Install

Install `CleanHit-1.2.0.zip` with Vortex, MO2, another mod manager, or manually. To install by hand, copy `CleanHit.esm` and `CleanHit - Main.ba2` into your `Data` folder and enable `CleanHit.esm`. It's a small (light) master, so it doesn't use a full plugin slot. Load order doesn't matter.

To turn it off without uninstalling, use the console with the quest's FormID, not its name. Starfield's console doesn't find a mod's quest by name. The FormID is `FE`, then the plugin's 3-digit slot (Vortex's Plugins tab, "Mod Index" column, for example `FE 01A`), then `800`. For example, `stopquest FE01A800` turns it off and `startquest FE01A800` turns it back on.

### Adding to or removing from a save

- **Adding:** it's safe to add to an existing save.
- **Removing:** it's safe to remove. Disable or remove the plugin. As with any scripted mod, the save keeps a little leftover script data, which is harmless.

### Debug messages and logging

Set **Show Debug Messages (PC only)** to ENABLE in Settings > Gameplay Options > Clean Hit (DISABLE by default) to see hits, eliminations and scan counts on screen. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini` and restart the game.

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. Clean Hit's lines start with "CleanHit:", and "CleanHit: 1.2.0 running" means the mod is running. Please include these lines if you report a problem.

## Requirements

Clean Hit has no requirements beyond the base game. It needs only `Starfield.esm`, and it doesn't need SFSE, Shattered Space or any other mod.

## Tested game version

It was tested on Starfield 1.16.244 (Steam). Version 1.1.1 passed its own in-game check on 2026-11-28, and version 1.2.0 passed its own on 2026-11-29. The 1.2.0 check covered takedowns and Helmets Protect, with hidden helmets included. The 1.2.0 timing fixes for Only Unseen Enemies haven't been tested in game yet.

Of the behavior added in 1.1.1, only one case hasn't been tested in game yet. A guard who forgives you after you pay a bounty should no longer be taken out by a noggin shot. If you get the chance, please help test it. Get the guards to turn hostile, pay the bounty when a guard talks to you, wait until that guard has stopped fighting and searching (about 5 seconds or more), and then land a noggin shot on that guard. A guard that is still fighting or searching stays marked, so it can still be taken out. Save first, because this gives you a bounty. Let me know in the comments whether the guard was taken out. If you turn on Show Debug Messages (PC only), the on-screen messages show what Clean Hit decided, which helps a lot.

One question is also still open. It isn't proven yet whether the stealth meter's CAUTION stage already counts as seen by Only Unseen Enemies.

## Source code

The source (Papyrus scripts, the plugin builder and a YAML copy of the records) is on GitHub at https://github.com/taosecurity/CleanHit. The download holds only the built mod.

## License

The mod uses the MIT License (`LICENSE-CleanHit.txt` in the zip). You may use, change and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

- **SKK50** made [SKK Headshot Any Actor](https://www.nexusmods.com/starfield/mods/7124), which gave the idea of using the head condition. Clean Hit is a separate, much smaller mod written from scratch, with none of that mod's scripts or records.
- The Mutagen team's **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** was used to build the plugin, and **[Spriggit](https://github.com/Mutagen-Modding/Spriggit)** to keep a readable copy of it.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.
