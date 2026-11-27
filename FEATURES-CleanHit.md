# Clean Hit

Version: 1.0.1
Category: Gameplay
Also fits: Weapons
Why: It changes how fights play out (one-hit headshots against enemies) without adding any weapons or items.

## Short description

A shot that breaks a hostile NPC's head takes them out in one hit, and you still get the normal kill XP. Only your shots count, only enemies already hostile to you are affected, essential NPCs are never touched, and EM weapons stay non-lethal. The mod edits no vanilla records and doesn't need SFSE.

## Full description

A shot to the head that breaks a hostile NPC's head takes them out. "What counts" below gives the exact rule. You get the normal kill XP, just as if your weapon had finished them.

### What it does

- **Who it affects:** it affects non-essential NPCs and creatures within the mod's range of you. Characters the game marks essential (companions and key story NPCs, for example) are never affected.
- **What counts:** a target counts once the mod has marked it hostile to you. The mod marks it when it starts tracking a target that's already hostile to you (so an enemy that hasn't noticed you yet counts), when the target enters combat with you, or when you land a non-EM hit on it while it's hostile. Once it's marked, your hit takes it out if its head is broken when the hit lands, whatever broke it and wherever the hit lands. Heads are made very fragile, so one head shot usually does it.
- **What never counts:** your hit on a target the mod hasn't marked hostile never counts, so a surprise headshot on a friendly or neutral NPC doesn't take them out. EM hits never count, so EM weapons stay non-lethal. Hits from companions and enemies never take anyone out: they can break a target's head, but the takedown waits for your hit. Nothing changes for headshots against you.
- **XP and credit:** the game treats each elimination as your kill. You get the usual kill XP, and quest objectives, bounties and kill counts see it as yours.

### What it doesn't do

- It has no menu and no items. Its one setting, Show Debug Messages (PC only), is in Settings > Gameplay Options > Clean Hit.
- It doesn't change vanilla records. The plugin only adds its own records, so it shouldn't conflict with other mods.
- It doesn't change factions, quests, companions or crime, and it doesn't change how kill XP works anywhere else.

### Limits

- **Range:** NPCs and creatures become targets once they're within 200 m of you. Every 2 seconds the mod looks at the 40 closest and adds any that aren't targets yet, and a target stays one until it's about 300 m away, unloads or dies.
- **Creatures and robots:** the mod is aimed at human NPCs. Robots are never affected, because their races don't carry the human or creature keyword the mod looks for. It only affects actors whose head condition the game tracks, so some creatures may not be affected either.
- **Staying hostile:** a target the mod has marked hostile stays marked while it's near you, even if it surrenders or turns friendly again (after you pay a bounty, for example), so the rule in What counts still applies to it.

### Install

Install `CleanHit-1.0.1.zip` with Vortex, or copy `CleanHit.esm` and `CleanHit - Main.ba2` into your `Data` folder and enable `CleanHit.esm`. It's a small (light) master, so it doesn't use a full plugin slot.

### Adding to or removing from a save

- **Adding:** it's safe to add.
- **Removing:** it's safe to remove. Disable or remove the plugin. As with any scripted mod, the save keeps a little leftover script data, which is harmless.

### Debug messages and logging

Set **Show Debug Messages (PC only)** to ENABLE in Settings > Gameplay Options > Clean Hit (DISABLE by default) to see hits, eliminations and scan counts on screen. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini` and restart the game:

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. Clean Hit's lines start with `CleanHit:`. Please include them if you report a problem.

## Requirements

Clean Hit has no requirements beyond the base game. It needs only `Starfield.esm`, and it doesn't need SFSE, Shattered Space or any other mod.

## Tested game version

It was tested on Starfield 1.16.244 (Steam) from 2026-11-02, against human enemies at close range and at 50-73 m with long guns. Version 1.0.1 passed its own in-game check on 2026-11-27.

## Source code

The source (Papyrus scripts, the plugin builder and a YAML copy of the records) is on GitHub: https://github.com/taosecurity/CleanHit. The download holds only the built mod.

## License

The mod uses the MIT License. You may use, change and share Clean Hit, including in your own mods, as long as you keep the copyright notice (`LICENSE-CleanHit.txt` in the zip).

## Credits and thank yous

- **SKK50** made [SKK Headshot Any Actor](https://www.nexusmods.com/starfield/mods/7124), which gave the idea of using head condition. Clean Hit is a separate, much smaller mod written from scratch, with none of that mod's scripts or records.
- The Mutagen team's **[Mutagen](https://github.com/Mutagen-Modding/Mutagen)** was used to build the plugin, and **[Spriggit](https://github.com/Mutagen-Modding/Spriggit)** to keep a readable copy of it.
- **Bethesda Game Studios** made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.5, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.
