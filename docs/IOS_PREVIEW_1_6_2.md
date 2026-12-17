# 1.6.2 iOS first compilation

Start the manual iOS workflow from GitHub Actions on main. Keep bake_shaders disabled for the first attempt; an optional separate run can request Godot shader baking (not guaranteed on a headless runner). Godot pins checked against the official release. Build discovers the exported scheme and checks the IPA device ARM64 Mach-O LC_BUILD_VERSION, bundle version and PCK. Five synthetic Mach-O parser tests run before export. AOT and Metal runtime compatibility remain unverified.

Expected output: OpenBioShock-1.6.2-alpha-ios-arm64-unsigned.ipa, checksum and source reference in OpenBioShock-ios-arm64-unsigned-preview. This requires valid Apple signing before installation; Sideloadly may sign a compatible IPA using the user's own Apple account. Do not send account passwords or signing secrets to the repository. No signing bypass is implemented. Device test on iPhone 13: check launch, import, first map, controls, audio, pause, save/load, diagnostics. No native Bink decoder or runtime texture encoder yet.

Workflow dispatch must be initiated manually; no push trigger is added.

## Runner acquisition retry (2026-12-17)
The first run 49806400358 ended in failure after approximately 15 minutes; the package job was cancelled, no steps or artifacts were reported, and its log was unavailable. This is consistent with hosted macOS runner allocation failure, but the exact annotation was not retrievable. Source validation and managed desktop tests now execute on Ubuntu before the macOS export. The manual workflow defaults to macos-26-intel, with macos-26 available as an alternative. Both use Xcode's iphoneos SDK and retain the ARM64 target; host CPU is not device CPU. Runner availability and iOS compilation still require validation. Keep bake_shaders disabled for the first retry. Start a new Run workflow on main rather than rerunning the old revision.

## LOD regression hotfix (2026-12-17)
Run 49985059085 compiled C# with zero errors, but failed two static LOD grid tests (850 passed, 2 failed). The package job was skipped. Replace all-at-once vertex remapping with bounded local interior-edge collapse: require the link condition, preserve original boundary vertices, reject duplicate, reversed or degenerate affected faces, and continue testing independent candidate edges. Add boundary, winding and determinism checks. LOD remains optional; original geometry and collision remain untouched. New validation run still required (855 C# checks expected). No workflow trigger changed.
