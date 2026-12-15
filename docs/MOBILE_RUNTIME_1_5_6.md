# OpenBS 1.5.6 — native mobile runtime preparation

No build has been dispatched. Both Android and iOS export presets are experimental. The existing desktop Godot .NET project and upstream assets/licenses remain intact.

## Runtime
- Android/iOS detect platform and default to Mobile Preview. Mobile data roots are app-private `user://game-data/original` and `user://game-data/remastered`, resolved to real filesystem paths. The original root must contain `Content/Maps` and the other original game resources. Existing explicit environment variables take precedence. Saves/config stay in user://. Desktop Steam discovery is unchanged.
- The owner of a legitimate game copy must arrange a supported file transfer into the sandbox; this change does not implement Android SAF/content URI copying, iOS document picker/file sharing, archive extraction, or packaging game resources. No broad storage permissions requested.
- Independent touch IDs own movement and look zones. Drag left to move, drag center/right to look, tap/hold labeled action zones. Touch is automatically enabled on mobile except deterministic capture/playtest and can be previewed with OPENBIOSHOCK_TOUCH_CONTROLS=1. Movement is not injected as keyboard input. Cutscene locks and desktop simulation remain in control. HUD vitals move to top left in touch mode. Layout uses normalized viewport anchors, landscape orientation requested; safe-area, UI scale and accessibility need device validation.
- On application pause reset held touches and frame adaptation evidence, pause gameplay; resume only when lifecycle owns the pause. Existing pause menu remains paused. Focus loss and map changes reset touch state. GPU context recovery, process-death restoration and native system audio interruption recovery are not implemented.
- Audio mobile budgets: PCM cache 24 MiB vs 48, embedded 12 vs 24, retained PCM after map transition up to 8, one decode slot vs two, optional/total queue 24/64 vs 64/128. Tracked completions are still honored by existing code. These are cache limits, not total memory limits.
- Godot ETC2/ASTC asset import is enabled. Runtime original BC/DXT assets still use the 1.5.5 portable RGBA path; ETC2/ASTC runtime transcoding is not implemented. Future format preferences are Android ETC2 and iOS ASTC; actual GPU capabilities must be queried before upload.

## Manual export prerequisites
Use the matching Godot 4.7.2 .NET editor/templates, .NET SDK/platform workloads and supported platform tooling. Android ARM64 preset is configured for Gradle/APK, no signing secrets committed. iOS ARM64 preset requires macOS, Xcode, Apple development team and signing configuration; export to Xcode then build/archive/sign. Empty export paths and team ID deliberately require local configuration. Godot C# mobile export is experimental. Existing desktop native codec/process dependencies (including audio/video decode) need a separate platform audit; do not assume they work under mobile sandboxing or iOS AOT. Neither APK nor IPA has been generated.

References: https://docs.godotengine.org/en/4.7/tutorials/export/exporting_for_android.html ; https://docs.godotengine.org/en/4.7/tutorials/export/exporting_for_ios.html ; https://docs.godotengine.org/en/4.7/tutorials/scripting/c_sharp/index.html

## Validation pending
Verify compilation and 19 new pure checks manually. Test two/three simultaneous touches, canceled touches, pause and resumption with menu already open, cutscene locks, save/load, resize/safe areas, original-data loading and audio/decoder completion. Validate ARM64 exports on real Android and iOS devices, signing, shader features, audio/video codecs and memory. No successful device launch or performance claim.
