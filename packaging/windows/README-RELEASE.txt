OpenBioShock @VERSION@ | Windows x64 player preview
Based on Deep Sea Runtime; downstream branding changes dated 2026-12-14.

Extract the entire ZIP into a folder of its own. Double-click
OpenBioShock.exe. Use your own installation of the original BioShock
(2007) PC game. If the launcher opens, select the folder containing
Content\Maps if needed, then choose Play.
Keep the files from the ZIP together. You need a Direct3D 12-capable GPU
and driver. Godot and the .NET runtime are included.

The original installation supplies the maps, animations, sound and textures.
A separate BioShock Remastered installation can supply optional high-resolution
textures. Both installations are read-only. Full campaign compatibility is not verified. This is a technical alpha.

To open Welcome directly with original textures, open Command Prompt in the
extracted folder. Enter your original installation folder at the prompt.

    set /p "OPENBIOSHOCK_ORIGINAL_ROOT=Original BioShock (2007) folder: "
    OpenBioShock.exe -- --map 1-Welcome.bsm --texture-mode original

Click in the window, then use WASD and the mouse to move and look. Press E
to interact. If something differs from the original, press F10, describe
what happened, then choose Save Report and Open Folder to inspect the local
report. Open GitHub Issue lets you review a draft before submitting it.

This unsigned preview may trigger a Windows SmartScreen warning. To check a
download, run the following in Command Prompt beside the ZIP and compare the
result with the SHA-256 supplied by the distributor.

    certutil -hashfile OpenBioShock-@VERSION@-windows-x64.zip SHA256

Source for this build: @SOURCE@
Copyright (c) 2026 FrostySL. Deep Sea Runtime is an independent open-source
engine reimplementation licensed under GPL-3.0-only. See LICENSE and the
notices folder for the terms covering this engine and its dependencies.
You supply all commercial game data. BioShock and its assets belong to their
respective owners. This project has no affiliation with 2K or Take-Two.

Experimental mods: use Manage mods > Open folder in the launcher. See sdk/README.md in the source repository. Only PNG texture replacements are implemented.

Performance: select Very Low, 3D resolution Automatic (50%) or 70%, and 30 FPS on weaker PCs. Disable optional Remastered visuals. See docs/PERFORMANCE_1_4.md in the source repository. This is a technical preview; real performance and audio fidelity remain unverified.

1.4.1: Very Low limits eligible complete power-of-two DXT mip uploads to 512 pixels. Set OPENBIOSHOCK_PROFILE_LOG=1 before launch to obtain periodic profiling lines. See docs/PERFORMANCE_1_4_1.md. Real game performance is not yet measured.

1.4.2: large package files use on-demand physical reads. Very Low adds conservative opaque BSP batching, distant NPC visual pose pacing, and shorter ordinary light fade ranges. See docs/PERFORMANCE_1_4_2.md for local testing. Real campaign performance is not yet measured.

1.4.3: render-only static mesh compaction in Very Low, retired map and PCM cache trimming, opaque shader work reduction and memory profiling. See docs/PERFORMANCE_1_4_3.md. Retail performance is unverified.

1.5.0: optional background campaign map preparation (OPENBIOSHOCK_ASYNC_MAP=1), memory-pressure admission and audio cache tuning. GPU scene staging remains synchronous. See docs/PERFORMANCE_1_5_0.md.

1.5.1: optional compressed texture prewarm with OPENBIOSHOCK_ASYNC_MAP=1 and OPENBIOSHOCK_GPU_WARMUP=1. See docs/PERFORMANCE_1_5_1.md. Real performance not yet verified.

1.5.2: opt-in visibility and texture residency preview; see docs/PERFORMANCE_1_5_2.md. Default rendering remains unchanged apart from unclaimed prewarm cache cleanup.

1.5.3: opt-in decorative overlay instancing and compact shadow fade; mobile-preview light and pose tuning. See docs/PERFORMANCE_1_5_3.md.

1.5.4: Adaptive 3D resolution and Mobile Preview launcher options; optional OPENBIOSHOCK_STATIC_LOD=1 and OPENBIOSHOCK_LOW_COST_WATER=1. See docs/PERFORMANCE_1_5_4.md.

1.5.5: mobile renderer diagnostic preparation; optional OPENBIOSHOCK_PORTABLE_TEXTURES=1 forces portable RGBA texture decoding. See docs/PERFORMANCE_1_5_5.md. Windows remains the desktop preview, not a mobile build.

1.5.6: mobile runtime scaffolding and manual export presets; OPENBIOSHOCK_TOUCH_CONTROLS=1 enables experimental touch zones on desktop for testing. See docs/MOBILE_RUNTIME_1_5_6.md. No APK or IPA included.

1.5.7: experimental mobile compatibility and data import; see docs/MOBILE_COMPATIBILITY_1_5_7.md. No mobile binaries included.

1.5.8: mobile build readiness, optional Theora sidecar and precompressed texture cache, no mobile binary. See docs/MOBILE_BUILD_1_5_8.md.

1.6.0: separate manual Android preview workflow and local iOS Xcode-only preparation. No mobile binaries included. See docs/MOBILE_PREVIEW_1_6_0.md.

1.6.1: separate manual iOS ARM64 workflow; unsigned IPA requires Apple signing. See docs/IOS_PREVIEW_1_6_1.md.
