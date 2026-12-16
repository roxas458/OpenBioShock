# 1.6.2 iOS first compilation

Start the manual iOS workflow from GitHub Actions on main. Keep bake_shaders disabled for the first attempt; an optional separate run can request Godot shader baking (not guaranteed on a headless runner). Godot pins checked against the official release. Build discovers the exported scheme and checks the IPA device ARM64 Mach-O LC_BUILD_VERSION, bundle version and PCK. Five synthetic Mach-O parser tests run before export. AOT and Metal runtime compatibility remain unverified.

Expected output: OpenBioShock-1.6.2-alpha-ios-arm64-unsigned.ipa, checksum and source reference in OpenBioShock-ios-arm64-unsigned-preview. This requires valid Apple signing before installation; Sideloadly may sign a compatible IPA using the user's own Apple account. Do not send account passwords or signing secrets to the repository. No signing bypass is implemented. Device test on iPhone 13: check launch, import, first map, controls, audio, pause, save/load, diagnostics. No native Bink decoder or runtime texture encoder yet.

Workflow dispatch must be initiated manually; no push trigger is added.
