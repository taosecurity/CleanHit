# Clean Hit: notes for AI assistants

1. **Purpose.** Clean Hit is a Starfield mod: a player hit on a non-essential target that the mod has marked hostile, while the target's head is broken, eliminates it with normal kill XP. The README's "What it does" and "Limits" sections give the rules, and `Scripts/Source/CleanHit/TargetsScript.psc` is the authority. This repo is its source. Players install the built zip from https://www.nexusmods.com/starfield/mods/18947 or this repo's Releases page and don't need to build anything.

2. **Layout.**
   - `Scripts/Source/CleanHit/*.psc` holds the two Papyrus scripts (QuestScript and TargetsScript), which are all Clean Hit's own.
   - `Builder/` holds a C# program (.NET 9, Mutagen 0.54.4, BuildKit 0.6.2 from nuget.org) that writes `CleanHit.esm`. It is the only source of the plugin. `Builder/ids.lock.json` fixes the FormIDs. Never delete it or renumber an entry; remove an entry only together with its record.
   - `yaml/` holds Spriggit YAML made from the built plugin. It is generated, so never edit it by hand.
   - `sfmod.json` is the sf-mod-build project file (plugin name, version, script namespace, builder, zip layout).
   - `build.sh` runs the build.

3. **Prerequisites.** The build needs Windows, Starfield on Steam with the Starfield Creation Kit installed (it provides `Tools\Papyrus Compiler\PapyrusCompiler.exe`, `Tools\Archive2\Archive2.exe` and the game's script sources), the .NET 9 SDK, sf-mod-build 0.5.1 or later (https://github.com/taosecurity/sf-mod-build/releases) on PATH, and Git Bash. sf-mod-check (https://github.com/taosecurity/sf-mod-check/releases) on PATH is optional.

4. **Prove the tools are there.** `sf-mod-build --help` prints its usage. `dotnet --list-sdks` lists a 9.0.x SDK (the builder targets .NET 9, so a newer SDK alone isn't enough).

5. **Build.** In Git Bash in the repo folder: `./build.sh`. It writes `dist/CleanHit.esm`, `dist/CleanHit - Main.ba2`, `dist/CleanHit-<version>.zip` and the Xbox archive in `creations-out/`. The log is `.build/sf-mod-build.log`.

6. **Settings.** These environment variables are optional: `SF_MOD_BUILD` (path of sf-mod-build.exe), `SF_MOD_CHECK` (the full path of sf-mod-check.exe; without it, sf-mod-build looks for sf-mod-check on PATH), `STARFIELD_DIR` (the game folder that holds `Data`), `SPRIGGIT_CLI` (path of `Spriggit.CLI.exe`; when set, `yaml/` is regenerated, reading the masters from `STARFIELD_DIR`'s `Data` folder or the default Steam one), `SPRIGGIT_VERSION` (default 0.41.0; the committed YAML was made with the unpublished fork package 0.41.1-taosecurity.4, so 0.41.0 renames some magic effect fields).

7. **Exit codes.** `build.sh` exits 0 when the build (and the zip check, when sf-mod-check is found) passes, and non-zero at the first step that fails, with the reason on stderr or in the log.

8. **Changing the mod.** Change the scripts or the builder, bump `version` in `sfmod.json` and `ModVersion` in `Scripts/Source/CleanHit/QuestScript.psc`, update the version text in `README.md` and `FEATURES-CleanHit.md` (both ship in the zip), add a `CHANGELOG.md` section, and rebuild. New records go after the existing ones so earlier FormIDs don't move. The plugin must keep editing no vanilla records. Never compile the scripts with `-release`: it strips the `Debug.Trace` log lines.

9. **Limits.** The build reads the game's files and writes inside this folder (`dist/`, `creations-out/`, `.build/`, `Builder/bin` and `Builder/obj`, and `yaml/` when `SPRIGGIT_CLI` is set). Outside it, `dotnet` and Spriggit download their packages from nuget.org into the usual NuGet and Spriggit caches. It uploads nothing. Don't commit built files (`.esm`, `.ba2`, `.pex`, zips) or any game files.
