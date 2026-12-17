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
out="$PWD/artifacts/mobile/ios-project"
mkdir "$out"
# Godot's iOS export keeps managed publish outputs in the project directory.
# Keep the snapshot alive until the downstream Xcode build completes.
printf '%s\n' "$scratch" > "$PWD/tmp/ios-export-source.txt"
collect_logs() {
    local rc=$?
    local logroot="$HOME/Library/Application Support/Godot"
    if [[ -d "$logroot" ]]; then
        mkdir -p "$out/msbuild-diagnostics"
        while IFS= read -r -d '' log; do
            local parent
            parent="$(basename "$(dirname "$log")")"
            cp "$log" "$out/msbuild-diagnostics/$parent-$(basename "$log")" || true
        done < <(find "$logroot" -type f \( -name 'msbuild_log.txt' -o -name 'msbuild_issues.csv' -o -name 'msbuild.binlog' \) -print0)
    fi
    if [[ "$rc" != 0 ]]; then
        for log in "$out"/msbuild-diagnostics/*msbuild_log.txt; do
            [[ -f "$log" ]] || continue
            echo "=== $(basename "$log") ==="
            tail -n 150 "$log" || true
        done
    fi
    return "$rc"
}
trap collect_logs EXIT
git archive "$revision" | tar -xf - -C "$scratch"
python3 scripts/prepare-ios-icons.py "$scratch/game"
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
"$GODOT_MONO" --headless --verbose --path "$scratch/game" --editor --import --log-file "$out/import.log"
# Run the same device publish configuration explicitly before Godot export so that
# the first real MSBuild/AOT error is printed directly and preserved in CI artifacts.
(
    cd "$scratch/game"
    dotnet publish DeepSea.Game.csproj -c ExportDebug -r ios-arm64 --self-contained true \
        -p:GodotTargetPlatform=ios -p:DebugType=None -p:DebugSymbols=false \
        -o "$scratch/ios-publish-preflight" -v:minimal \
        -bl:"$out/ios-publish.binlog"
) 2>&1 | tee "$out/ios-publish.log"
"$GODOT_MONO" --headless --verbose --path "$scratch/game" --export-debug "iOS ARM64 Experimental" "$out/OpenBioShock.ipa" --log-file "$out/export.log"
if grep -Eq '^(SCRIPT )?ERROR:' "$out/import.log" "$out/export.log"; then exit 1; fi
project="$(find "$out" -name '*.xcodeproj' -type d -print -quit)"
[[ -n "$project" ]] || { echo "No Xcode project exported"; exit 1; }
printf 'Revision: %s\nVersion: %s\nXcode project only, not a signed IPA.\n' "$revision" "$version" > "$out/SOURCE.txt"
echo "Exported Xcode project: $out"
