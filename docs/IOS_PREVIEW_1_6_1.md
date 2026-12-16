# OpenBS 1.6.1 — iOS native preview preparation

No build has been dispatched. The iOS workflow is manual only: Actions > OpenBS iOS ARM64 experimental preview > Run workflow. Android and desktop workflows remain manual.

The macOS runner installs .NET 10 iOS workload, checks Xcode/iphoneos SDK, compiles the desktop target and runs pure tests before attempting Godot .NET iOS export. The pinned 4.7.2 macOS editor and matching iOS template are hash-checked. Godot performs its platform-specific managed publish/AOT integration; Xcode attempts a device ARM64 build with code signing disabled. Compatibility of the selected workload/Xcode version and Godot's AOT integration must be established by the first actual run.

The workflow intentionally produces an UNSIGNED IPA archive only if Xcode succeeds. An optional repository variable OPENBS_APPLE_TEAM_ID can supply a real team ID; otherwise the export script uses a dummy team value exclusively for unsigned project generation. If Godot rejects it, configure the actual team ID. No signing certificates or provisioning profiles are stored. The unsigned IPA cannot be installed directly on iPhone. Use valid Apple development signing for device tests. An Xcode project and diagnostic logs are separate artifacts. No signed distribution or TestFlight submission is performed.

Target: iPhone 13 / A15-class hardware, iOS 16 minimum for Metal. Default Mobile Preview stays low-cost; on iOS Adaptive resolution defaults to 85% starting scale with 50% floor and uncapped sessions target 30 FPS. User-selected fixed scale and explicit FPS remain supported. Disable optional speculative GPU warmup on iOS to limit transition peaks. Gate SDFGI even in debug environment on backend capabilities. Native Metal driver and Mobile Renderer were already requested in project settings. No measured A15 performance, confirmed shader compilation, or fixed device-specific crash is claimed.

Device checklist after signing: launch, import original user-owned data, first map, safe-area touch, audio and movie fallback, pause/resume, save/load, monitor 30 FPS and memory pressure; collect user://diagnostics/mobile-preview.log plus system diagnostics. No original retail assets included. Full AOT/linker audit, native Bink playback and runtime texture compression remain incomplete.

References: https://docs.godotengine.org/en/4.7/tutorials/export/exporting_for_ios.html ; https://docs.godotengine.org/en/4.7/classes/class_editorexportplatformios.html ; https://docs.godotengine.org/en/4.7/about/system_requirements.html
