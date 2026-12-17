#!/usr/bin/env bash
# Produces an unsigned IPA-shaped archive, NOT an installable signed build.
set -euo pipefail
cd "$(dirname "$0")/.."
[[ "$(uname -s)" == Darwin ]] || { echo "macOS required"; exit 1; }
version="$(tr -d '\r\n' < VERSION)"
[[ "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[a-zA-Z0-9.-]+)?$ ]] || exit 1
# Godot requires a team field for project export. A placeholder is for unsigned compile only.
export OPENBS_APPLE_TEAM_ID="${OPENBS_APPLE_TEAM_ID:-0000000000}"
# Keep the project snapshot until Xcode has finished linking.
cleanup_source() {
    if [[ -f "$PWD/tmp/ios-export-source.txt" ]]; then
        local source
        source="$(cat "$PWD/tmp/ios-export-source.txt")"
        case "$source" in "$PWD"/tmp/ios.*) rm -rf "$source";; esac
        rm -f "$PWD/tmp/ios-export-source.txt"
    fi
}
trap cleanup_source EXIT
bash scripts/export-ios-project.sh
out="$PWD/artifacts/mobile"
project="$(find "$out/ios-project" -name '*.xcodeproj' -type d -print -quit)"
[[ -n "$project" ]]
xcodebuild -project "$project" -list -json > "$out/ios-targets.json"
scheme="$(python3 - "$out/ios-targets.json" <<'PY'
import json,sys
data=json.load(open(sys.argv[1]))["project"]
schemes=data.get("schemes",[])
if "OpenBioShock" in schemes: print("OpenBioShock")
elif len(schemes)==1: print(schemes[0])
else: raise SystemExit("Cannot identify unique app scheme: "+str(schemes))
PY
)"
xcodebuild -project "$project" -scheme "$scheme" -configuration Debug -sdk iphoneos \
  -destination 'generic/platform=iOS' -derivedDataPath "$PWD/tmp/ios-derived" \
  ARCHS=arm64 ONLY_ACTIVE_ARCH=NO CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO \
  build 2>&1 | tee "$out/ios-xcodebuild.log"
app="$(find "$PWD/tmp/ios-derived/Build/Products/Debug-iphoneos" -maxdepth 1 -name '*.app' -type d -print -quit)"
[[ -n "$app" ]]
exe="$(/usr/libexec/PlistBuddy -c 'Print CFBundleExecutable' "$app/Info.plist")"
lipo -verify_arch arm64 "$app/$exe"
xcrun vtool -show-build "$app/$exe" | tee "$out/ios-platform.log"
grep -Eq 'platform IOS( |$)' "$out/ios-platform.log"
stage="$(mktemp -d "$PWD/tmp/ios-ipa.XXXXXXXX")"
trap 'rm -rf "$stage"; cleanup_source' EXIT
mkdir "$stage/Payload"
ditto "$app" "$stage/Payload/OpenBioShock.app"
name="OpenBioShock-$version-ios-arm64-unsigned.ipa"
(cd "$stage" && /usr/bin/zip -qry "$stage/$name" Payload)
python3 scripts/verify-ios-package.py "$stage/$name" "$version"
mv "$stage/$name" "$out/$name"
(cd "$out" && shasum -a 256 "$name" > "$name.sha256")
printf 'Source: %s\nVersion: %s\nUNSIGNED. Requires valid Apple signing before installation.\n' "$(git rev-parse HEAD)" "$version" > "$out/IOS-SOURCE.txt"
mkdir -p "$out/notices"
cp LICENSE AUTHORS.md THIRD_PARTY.md MODIFICATIONS.md "$out/"
cp licenses/MoonSharp.txt "$out/notices/MOONSHARP.txt"
"$GODOT_MONO" --headless --path game --script packaging/windows/write-godot-notices.gd -- "$out/notices/GODOT.txt"
echo "Unsigned IPA archive: $out/$name"
