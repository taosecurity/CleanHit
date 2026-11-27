# Changelog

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
- Version 0.1.0 is the first build. It makes eliminations headshot-only and keeps the normal kill XP.
