# Changelog

## [1.2.1] - 2026-11-30

### What's new

- The plugin is smaller and cleaner. Ten records that nothing used any more are gone. They were an old debug Aid item, an old scanning method from early test builds, an unused global, an unused keyword and an unused form list. Three scripts that only served those records are gone too. Clean Hit now has 10 records and 2 scripts.
- The plugin's description and the descriptions of the Only Unseen Enemies and Helmets Protect settings use the same plain wording as the mod page.
- Nothing else changed. A comparison with the tested 1.2.0 plugin and scripts shows only these removals and the new text. The running line now says `CleanHit: 1.2.1 running`.
- Version 1.2.1 was not tested in game.

## [1.2.0] - 2026-11-29

### What's new

- **Helmets Protect (optional).** This is a third setting, off by default. When it is on, a shot to the noggin doesn't take out an enemy whose spacesuit helmet you can see. The mod asks the game the same question the game asks before it draws a helmet, so a helmet the game hides in breathable air doesn't protect, and hats and caps never do. Thanks GeekOnaLeash for the request. The setting is in Settings > Gameplay Options > Clean Hit.

- There are new log lines. The running line now ends with all three settings (`CleanHit: 1.2.0 running, debug messages false, only unseen false, helmets protect false`). With Helmets Protect on, `CleanHit: player hit <target> with <weapon>: its helmet is on (helmets protect), no takedown` appears when a helmet stopped the takedown, and the `head condition` hit line ends with `, no helmet showing` when no helmet was showing. With debug messages on, each tracking line ends with `helmet showing true` or `helmet showing false`.

- The plugin changed this time. It has one new option record, the Clean Hit option group lists it, and the quest's script properties gained the new option and the game's show-helmet condition. The scripts changed too.

### Example

With Papyrus logging on (the README says how) and Helmets Protect at ENABLE, the log shows when a helmet stopped a takedown and when an enemy with no helmet showing was taken out. These lines are from the 1.2.0 test run on 2026-11-29. The second enemy was in a breathable area, where a mod that hides NPC helmets had hidden its helmet.

    [21:27:18] CleanHit: 1.2.0 running, debug messages true, only unseen false, helmets protect true
    [21:27:45] CleanHit: player hit [Actor < (FF064BC2)>] with [Form <Sidestar (0026D95D)>]: its helmet is on (helmets protect), no takedown
    [21:33:39] CleanHit: player hit [Actor < (FF08F83E)>] with [Form <Sidestar (0026D95D)>], head condition 0.000000, no helmet showing
    [21:33:40] CleanHit: eliminated [Actor < (FF08F83E)>] with [Form <Sidestar (0026D95D)>]

### Fixes

- Three small timing fixes make Only Unseen Enemies more reliable. Your hit's time is now read before anything else, so a stealth shot is less likely to look later than the fight it started. A fight that starts during a scan is much less likely to lose its "has seen you" mark. With an automatic weapon, a noggin hit soon after a body hit that started the fight usually no longer counts as unseen. These fixes haven't been tested in game yet.

- A marked enemy that is still in a fight now keeps its hostile mark, even while it is fighting your companion instead of you. This applies whether or not Only Unseen Enemies is on. It also means a marked guard who forgives you while it is still fighting someone else stays marked until that fight is over.

- A rare, harmless Papyrus error ("Index 0 for GetAt is outside max range") no longer appears when an NPC leaves while a scan is running.

## [1.1.1] - 2026-11-28
- **Only Unseen Enemies (optional).** This is a second setting, off by default. When it is on, a shot to the noggin takes out an enemy only while that enemy hasn't spotted you. It works for each enemy separately. Once an enemy has spotted you or is fighting you, Clean Hit leaves that enemy alone until the fight is over and it has lost track of you. This is a gameplay feature that encourages stealth. Thanks yazdaann for the request. The setting is in Settings > Gameplay Options > Clean Hit.
- Also, hostility is now checked again on each hit. A target that surrenders, or guards who forgive you after you pay a bounty, are no longer taken out by a noggin shot. This is the change from 1.0.2, which was never released.
- These limits are known. The mod reads detection every 2 seconds, so an enemy that spots you less than about 2 seconds before your shot may still count. A hit within about a second of the enemy noticing you counts as unseen, because the takedown shot itself starts the fight. It isn't proven yet whether the stealth meter's CAUTION stage already counts as seen.
- There are new log lines. The running line now ends with the option's state (`CleanHit: 1.1.1 running, debug messages false, only unseen false`). The line `CleanHit: player hit <target> with <weapon>: it had seen you (only unseen enemies), no takedown` appears only when the option is on. The lines `CleanHit: <target> has seen you`, `CleanHit: <target> has seen you (in combat)` and `CleanHit: <target> calmed down, unseen again` go to the log only. They are written whether or not the option is on.
- The plugin changed this time, because it has one new option record. The scripts changed too.
- Version 1.1.0 was a test build and was never released. In it, an enemy in the middle of a fight with you could briefly count as unseen again, for example while it was shooting your companion or while you were behind cover. In 1.1.1 an enemy counts as unseen again only once it is out of combat and no longer detects you.

## [1.0.2] - 2026-11-27
- Hostility is checked again on each of your hits, and every 2 seconds for each marked target. A target that isn't hostile to you any more (it surrendered, or guards forgave you after you paid a bounty) loses its mark, so a noggin shot no longer takes it out. The log shows `CleanHit: player hit ... not hostile any more, no takedown`, or `CleanHit: <target> isn't hostile any more, mark dropped` when a scan drops the mark.
- Everything else works as before: EM hits, essential NPCs and the shot that starts a fight never count, and hits from companions and enemies only break heads. The plugin is unchanged; only the scripts changed.

## [1.0.1] - 2026-11-27
- The debug option's description now ends "DISABLE: Default value of this option." and says "Set it to ENABLE when reporting a problem", so it matches the option's ENABLE and DISABLE values. Nothing else changed from 1.0.0.

## [1.0.0] - 2026-11-27
- First full release. It is the same as 0.1.12, which passed on 2026-11-26; only the version number changed.

## [0.1.12] - 2026-11-18
- Version 0.1.12 moves the builder to BuildKit (with an ID lock) and labels the debug option "Show Debug Messages (PC only)".
- `build.sh -Xbox` made the build for Creations. Since the move to sf-mod-build, the Xbox archive is made when `sfmod.json` has `"xbox": true`.
- The test plan for 0.1.12 has a smoke test, log rules and a results log.

## [0.1.11] - 2026-11-02
- In version 0.1.11, the debug messages became a Gameplay Option, and the Aid toggle was taken back.
- The zips carry `LICENSE-CleanHit.txt` (MIT License).
- An in-game retest on 2026-11-16 showed that 0.1.11 worked perfectly.

## [0.1.10] - 2026-11-02
- Version 0.1.10 handles one hit at a time per target, and it logs "in combat" once per target.

## [0.1.9] - 2026-11-02
- Version 0.1.9 finds nearby NPCs with a finder quest instead of FindAllReferencesWithKeyword.

## [0.1.8] - 2026-11-02
- Version 0.1.8 adds a debug toggle Aid item and a "running" notice on start and on load.

## [0.1.7] - 2026-10-30
- Version 0.1.7 finds NPCs with a once-a-second scan instead of the cloak.

## [0.1.6] - 2026-10-30
- Version 0.1.6 checks hostility when the hit lands, uses a wider range and shows distances in the debug lines.

## [0.1.5] - 2026-10-30
- Version 0.1.5 reads the head again after a non-weapon hit.

## [0.1.4] - 2026-10-30
- Version 0.1.4 turns the debug switch on through `cqf CleanHit_Quest SetDebug`, because the console `set` command can't find globals by name.

## [0.1.3] - 2026-10-30
- Version 0.1.3 adds a debug mode (`CleanHit_Debug`) with a target probe.
- The debug records are created last, so existing FormIDs don't move.

## [0.1.2] - 2026-10-29
- Version 0.1.2 gives the spell effects EFIF and MUID, and it logs targets and hits.

## [0.1.1] - 2026-10-29
- Version 0.1.1 is compiled without `-release`.

## [0.1.0] - 2026-10-29
- Version 0.1.0 is the first build. It makes a noggin shot the only way to take out a target, and keeps the normal kill XP.
