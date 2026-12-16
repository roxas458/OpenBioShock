#!/usr/bin/env bash
# Explicit manual export on a Mac with Godot .NET templates and Xcode installed.
set -euo pipefail
cd "$(dirname "$0")/.."
[[ "$(uname -s)" == Darwin ]] || { echo "macOS required"; exit 1; }
: "${GODOT_MONO:?Set GODOT_MONO to the absolute path of Godot 4.7.2 .NET executable}"
: "${OPENBS_APPLE_TEAM_ID:?Set the local Apple team ID}"
[[ "$OPENBS_APPLE_TEAM_ID" =~ ^[A-Z0-9]{10}$ ]] || { echo "Invalid team ID"; exit 1; }
test -x "$GODOT_MONO"
xcodebuild -version
dotnet --version
"$GODOT_MONO" --version | grep -F '4.7.2.stable.mono'
version="$(tr -d '\r\n' < VERSION)"
revision="$(git rev-parse HEAD)"
[[ -z "$(git status --porcelain --untracked-files=normal)" ]] || { echo "Use a clean source tree"; exit 1; }
mkdir -p tmp artifacts/mobile
scratch="$(mktemp -d "$PWD/tmp/ios.XXXXXXXX")"
trap 'rm -rf "$scratch"' EXIT
git archive "$revision" | tar -xf - -C "$scratch"
python3 - "$scratch/game/export_presets.cfg" <<'PY'
import os,sys,pathlib
p=pathlib.Path(sys.argv[1])
s=p.read_text()
old='application/app_store_team_id=""'
if s.count(old)!=1: raise SystemExit("Expected empty local team ID")
s=s.replace(old,'application/app_store_team_id="'+os.environ["OPENBS_APPLE_TEAM_ID"]+'"')
# Keep optional shader baking confined to the iOS preset in this isolated source snapshot.
if os.environ.get("OPENBS_IOS_SHADER_BAKE")=="1":
    marker="[preset.3.options]"
    if s.count(marker)!=1: raise SystemExit("iOS preset missing")
    s=s.replace(marker,marker+"\nshader_baker/enabled=true",1)
p.write_text(s)
PY
out="$PWD/artifacts/mobile/ios-project"
mkdir "$out"
"$GODOT_MONO" --headless --path "$scratch/game" --editor --import --log-file "$out/import.log"
"$GODOT_MONO" --headless --path "$scratch/game" --export-debug "iOS ARM64 Experimental" "$out/OpenBioShock.ipa" --log-file "$out/export.log"
if grep -Eq '^(SCRIPT )?ERROR:' "$out/import.log" "$out/export.log"; then exit 1; fi
project="$(find "$out" -name '*.xcodeproj' -type d -print -quit)"
[[ -n "$project" ]] || { echo "No Xcode project exported"; exit 1; }
printf 'Revision: %s\nVersion: %s\nXcode project only, not a signed IPA.\n' "$revision" "$version" > "$out/SOURCE.txt"
echo "Exported Xcode project: $out"
