#!/usr/bin/env bash
# Builds Clean Hit from source with sf-mod-build (https://github.com/taosecurity/sf-mod-build).
# sf-mod-build reads sfmod.json: it compiles the Papyrus scripts with the Creation Kit's compiler (never -release),
# writes CleanHit.esm with the builder in Builder/ (Mutagen + BuildKit), packs "CleanHit - Main.ba2" (and the Xbox
# archive in creations-out/) with the Creation Kit's Archive2, writes dist/CleanHit-<version>.zip, and checks the zip
# with sf-mod-check when it can find it.
#
# Run from Git Bash in this folder:
#   ./build.sh [version]          the version lives in sfmod.json; a version given here must match it
#
# Settings (environment variables, all optional):
#   SF_MOD_BUILD   path of sf-mod-build.exe (default: sf-mod-build on PATH)
#   SF_MOD_CHECK   full path of sf-mod-check.exe, for the zip check and BuildKit's gap check (default: sf-mod-build
#                  looks for sf-mod-check on PATH itself)
#   STARFIELD_DIR  the game folder, the one that holds Starfield.exe and Data (default: sf-mod-build finds the Steam copy)
#   SPRIGGIT_CLI   path of Spriggit.CLI.exe; when set, yaml/ is regenerated from the new plugin (see the README)
#   SPRIGGIT_VERSION  the Spriggit.Yaml.Starfield package for that step (default 0.41.0; the committed yaml/ was
#                  made with the unpublished fork package 0.41.1-taosecurity.4, so 0.41.0 renames some fields)
set -euo pipefail
cd "$(dirname "$0")"
P=CleanHit
VERSION=$(sed -n 's/^ *"version": *"\([0-9.]*\)".*/\1/p' sfmod.json | head -1)
[ -n "$VERSION" ] || { echo "build.sh: sfmod.json has no version" >&2; exit 1; }
[ -z "${1:-}" ] || [ "$1" = "$VERSION" ] || { echo "build.sh: sfmod.json says $VERSION, not $1: change the version there" >&2; exit 1; }

SMB="${SF_MOD_BUILD:-sf-mod-build}"
command -v "$SMB" >/dev/null 2>&1 || {
  echo "build.sh: sf-mod-build not found. Install it from https://github.com/taosecurity/sf-mod-build/releases" >&2
  echo "          and put it on PATH, or set SF_MOD_BUILD to the full path of sf-mod-build.exe." >&2
  exit 1
}

args=(build --log .build/sf-mod-build.log)
[ -z "${STARFIELD_DIR:-}" ] || args+=(--game "$STARFIELD_DIR")
# Without SF_MOD_CHECK, sf-mod-build looks for sf-mod-check on PATH by itself.
if [ -n "${SF_MOD_CHECK:-}" ]; then
  case "$SF_MOD_CHECK" in *.exe|*.EXE) ;; *) echo "build.sh: SF_MOD_CHECK must be the full path of sf-mod-check.exe, ending in .exe: $SF_MOD_CHECK" >&2; exit 1 ;; esac
  [ -f "$SF_MOD_CHECK" ] || { echo "build.sh: SF_MOD_CHECK not found: $SF_MOD_CHECK (give the full path of sf-mod-check.exe)" >&2; exit 1; }
  args+=(--checker "$SF_MOD_CHECK")
fi

mkdir -p .build
"$SMB" "${args[@]}"
echo "Built dist/$P-$VERSION.zip (log: .build/sf-mod-build.log)"

if [ -n "${SPRIGGIT_CLI:-}" ]; then
  echo "== Spriggit YAML (yaml/)"
  GAME="${STARFIELD_DIR:-C:/Program Files (x86)/Steam/steamapps/common/Starfield}"
  [ -f "$SPRIGGIT_CLI" ] || { echo "build.sh: SPRIGGIT_CLI not found: $SPRIGGIT_CLI" >&2; exit 1; }
  # Replace yaml/ only when it is an earlier Spriggit output, and only after the new copy is written.
  if [ -d yaml ] && [ -n "$(ls -A yaml)" ] && [ ! -f yaml/spriggit-meta.json ]; then
    echo "build.sh: refusing to replace yaml/: it is not a Spriggit folder" >&2; exit 1
  fi
  rm -rf .build/yaml-new
  "$SPRIGGIT_CLI" serialize -i "dist/$P.esm" -o .build/yaml-new -g Starfield -p Spriggit.Yaml.Starfield \
    -v "${SPRIGGIT_VERSION:-0.41.0}" -d "$GAME/Data"
  [ -f .build/yaml-new/spriggit-meta.json ] || { echo "build.sh: Spriggit wrote no YAML; yaml/ is unchanged" >&2; exit 1; }
  rm -rf yaml && mv .build/yaml-new yaml || {
    echo "build.sh: couldn't replace yaml/ (is a file in it open?). The new copy is in .build/yaml-new;" \
      "'git checkout -- yaml' restores the committed one." >&2
    exit 1
  }
  echo "Wrote yaml/ with Spriggit.Yaml.Starfield ${SPRIGGIT_VERSION:-0.41.0}"
fi
