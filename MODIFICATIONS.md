# Downstream modifications

2026-12-14 — OpenBioShock 0.3.2-alpha, maintained by roxas458.

The original snapshot was moved to the root, with the original solution renamed OpenBioShock.sln (content unchanged). Upstream administrative files and workflows are retained as inactive reference material in third_party/deep-sea-runtime-metadata. The complete original snapshot remains available at commit dc8480a9d4b32630108c1d16db24f6d8257959ad.

Modified upstream files:
- .gitignore
- game/project.godot
- game/Scripts/PlayerLauncher.cs
- scripts/build.ps1
- scripts/verify-window.ps1
- scripts/package-windows.ps1
- scripts/verify-windows-package.py
- packaging/windows/README-RELEASE.txt

Changes are limited to branding, build/verification paths, package and executable names, and additional ignore patterns. The original engine code, internal assembly names, namespaces and license notices are preserved apart from the launcher display string. Every changed source file is marked with a dated modification notice. The prior 0.3.0 temporary packaging wrapper is replaced by the root native export script.

## 0.4.0-alpha — 2026-12-14

Additional downstream changes in upstream-derived files:
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- scripts/verify-windows-package.py
- src/DeepSea.Packages/BsmLevel.cs
- src/DeepSea.Packages/GamePaths.cs
- tests/DeepSea.Tests/GamePathsTests.cs
- tests/DeepSea.Tests/TestGameData.cs
- tools/DeepSea.Inspector/Program.cs

Shader inventory validation, campaign map discovery, branded installation paths, audit CLI, launcher status and versioned packaging. Original notices and internal assembly identities retained.

## 0.5.0-alpha — 2026-12-14

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/NativeRigPlayer.cs
- game/Scripts/PickupAim.cs
- game/Scripts/PlayerController.cs
- game/Scripts/PlayerLauncher.cs
- game/shaders/Water.gdshader
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- tests/DeepSea.Tests/Program.cs

Rendering budgets, screen-relative look, animation timing, stale attachments, water shader, pickup targeting, map diagnostics and version branding. Upstream attribution and licenses retained.

## 0.6.0-alpha — 2026-12-14

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GameplayHud.cs
- game/Scripts/PauseMenu.cs
- game/Scripts/PlayerController.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- tests/DeepSea.Tests/Program.cs

Launcher, HUD, pause, save recovery, map loading and version branding. Upstream attribution and licenses retained.

## 0.7.0-alpha — 2026-12-14

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/MoverRuntimeHost.cs
- game/Scripts/PlayerLauncher.cs
- game/Scripts/WorldSoundChannel.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- src/DeepSea.Core/CutsceneDirector.cs
- src/DeepSea.Core/EnemyAiCore.cs
- tests/DeepSea.Tests/Program.cs
- tools/DeepSea.Inspector/Program.cs

Transition lifecycle, NPC path queue, floor matching, sound channels, cutscene callback generation and version branding. Upstream attribution and licenses retained.

## 0.8.0-alpha — 2026-12-14

Changed upstream-derived files:
- game/Scripts/AudioManager.cs
- game/Scripts/DeepSeaApp.cs
- game/Scripts/PlayerLauncher.cs
- game/export_presets.cfg
- packaging/windows/README-RELEASE.txt
- scripts/bootstrap.ps1
- scripts/package-windows.ps1
- src/DeepSea.Packages/UnrealPackage.cs
- tests/DeepSea.Tests/Program.cs

Linux export, package resource caching, bounded audio concurrency, memory diagnostics and version branding. Upstream attribution and licenses retained.

## 0.9.0-alpha — 2026-12-14

Changed upstream-derived files:
- game/Scripts/AudioManager.cs
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GameplayHud.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- src/DeepSea.Packages/UnrealPackage.cs
- src/DeepSea.Packages/UnrealReader.cs
- tests/DeepSea.Tests/Program.cs

Package bounds, save validation, transition staging, audio generation guards, HUD update and version branding. Upstream attribution and licenses retained.

## 1.0.0-alpha — 2026-12-14

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- scripts/verify-windows-package.py

Launcher smoke mode, original textures default, fullscreen preservation, source notices in Windows package and alpha version branding. Upstream attribution retained.

## 1.1.0-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/GodotMaterialFactory.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- tests/DeepSea.Tests/Program.cs

Data-only mod selection, texture resource overlays, tests and packaging version. Original attribution retained.

## 1.2.0-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- scripts/verify-windows-package.py
- src/DeepSea.Core/DeepSea.Core.csproj
- tests/DeepSea.Tests/Program.cs
- tools/DeepSea.Inspector/Program.cs

Opt-in restricted Lua map event, mod dependencies, resource inspection and package dependency verification. MoonSharp license retained. Original attribution retained.

## 1.3.0-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/AudioManager.cs
- game/Scripts/DeepSeaApp.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- src/DeepSea.Core/GameplayState.cs
- tests/DeepSea.Tests/Program.cs

Decorative GLB props, PCM WAV overrides, mod-aware saves, asset inventory and version branding. Upstream attribution retained.

## 1.4.0-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/AudioManager.cs
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- tests/DeepSea.Tests/Program.cs

Very Low render profile, 3D resolution scale, bounded audio caching, shared decoding tasks, playback sequencing and performance diagnostics. Also corrects 1.3.0 JSON iteration. Upstream attribution retained.

## 1.4.1-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/EnemyManager.cs
- game/Scripts/GodotMaterialFactory.cs
- game/Scripts/NativeRigPlayer.cs
- game/Scripts/PlayerLauncher.cs
- game/Scripts/WorldSoundChannel.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- tests/DeepSea.Tests/Program.cs

Compressed mip tail uploads, animation lookup caching, spatial occlusion probe pacing, periodic performance logging and version branding. Upstream attribution retained.

## 1.4.2-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/AudioManager.cs
- game/Scripts/EnemyManager.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/NativeRigPlayer.cs
- game/Scripts/PlayerLauncher.cs
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- src/DeepSea.Packages/UnrealPackage.cs
- tests/DeepSea.Tests/Program.cs

File-backed large package reads, remote visual pose pacing, physics query reuse, bounded opaque BSP render batching, ordinary light fade tuning, audio backlog and sample identity fixes. Original attribution retained.

## 1.4.3-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/AudioManager.cs
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/PlayerLauncher.cs
- game/shaders/PbrOpaque.gdshader
- game/shaders/PbrOpaque2S.gdshader
- packaging/windows/README-RELEASE.txt
- scripts/package-windows.ps1
- src/DeepSea.Packages/UnrealPackage.cs
- tests/DeepSea.Tests/Program.cs

Render-only mesh compaction, conservative shader work reduction, cache trimming and memory diagnostics. Original attribution retained.

## 1.5.0-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/AudioManager.cs
- game/Scripts/WorldSoundChannel.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/PlayerLauncher.cs
- scripts/package-windows.ps1
- packaging/windows/README-RELEASE.txt
- tests/DeepSea.Tests/Program.cs

Optional background preparation, memory admission and audio safeguards. Corrected upstream layout flags for two previously modified shaders; pinned originals and attribution preserved.

## 1.5.1-alpha — 2026-12-15

Changed upstream-derived files:
- game/Scripts/DeepSeaApp.cs
- game/Scripts/GodotMaterialFactory.cs
- game/Scripts/GodotLevelBuilder.cs
- game/Scripts/WorldSoundChannel.cs
- game/Scripts/PlayerLauncher.cs
- scripts/package-windows.ps1
- packaging/windows/README-RELEASE.txt
- tests/DeepSea.Tests/Program.cs

Optional incremental texture prewarm, CPU BSP batching, spatial audio assignment reduction. Attribution and pinned manifest preserved.

### 1.5.1 packaging correction

Updated `scripts/package-windows.ps1` and `packaging/windows/README-RELEASE.txt` (upstream-derived) together with downstream desktop packaging and CI. Archive and artifact names derive from VERSION, preserving source and checksum verification.

## 1.5.2-alpha — 2026-12-15

Changed upstream-derived `game/Scripts/DeepSeaApp.cs`, `GodotMaterialFactory.cs`, `GodotLevelBuilder.cs`, `PlayerLauncher.cs`, `tests/DeepSea.Tests/Program.cs` and `packaging/windows/README-RELEASE.txt`. Optional occluders, finer render-only BSP grouping and speculative texture residency. Original sources and attribution preserved.

## 1.5.3-alpha — 2026-12-15

Changed upstream-derived `game/Scripts/RemasteredSceneryOverlayBuilder.cs`, `GodotLevelBuilder.cs`, `EnemyManager.cs`, `PlayerLauncher.cs`, `tests/DeepSea.Tests/Program.cs` and `packaging/windows/README-RELEASE.txt`. Render-only instancing, compaction, light and pose policies. Desktop CI now manual. Upstream attribution retained.

## 1.5.4-alpha — 2026-12-15

Changed upstream-derived `game/Scripts/DeepSeaApp.cs`, `RemasteredSceneryOverlayBuilder.cs`, `GodotMaterialFactory.cs`, `WorldEffectsRenderer.cs`, `PlayerLauncher.cs`, `game/shaders/Water.gdshader`, `tests/DeepSea.Tests/Program.cs` and `packaging/windows/README-RELEASE.txt`. Optional adaptive resolution, static LOD index generation, mobile visual budgets. Preserve upstream attribution and source inventory.

## 1.5.5-alpha — 2026-12-15

Modified upstream-derived `game/project.godot`, `game/Scripts/DeepSeaApp.cs`, `GodotMaterialFactory.cs`, `WorldEffectsRenderer.cs`, `PlayerLauncher.cs`, `game/shaders/PbrTransparent.gdshader`, `PbrTransparent2S.gdshader`, `tests/DeepSea.Tests/Program.cs`, `packaging/windows/README-RELEASE.txt`. Mobile backend preparation, portable texture path, transparent shader and particle budgets. Upstream attribution retained.

## 1.5.6-alpha — 2026-12-15

Modified upstream-derived mobile input integration, HUD, launcher, audio manager, project/export settings, test registration and release documentation. Added original-file sandbox adapter and pure touch/lifecycle/audio policy. Original upstream notices and inventory retained.

## 1.5.7-alpha — 2026-12-15

Mobile data import, safe area mapping, FSB input validation, Bink mobile guard, quicksave JSON source generation and lifecycle cleanup. Updated export presets, test registration and docs. Original upstream notices retained.

## 1.5.8-alpha — 2026-12-15

Mobile import cancellation, guarded map preparation, native Theora sidecars, optional precompressed mobile texture cache, Lua AOT guard, export readiness diagnostics and tests. Preserve upstream attribution.

## 1.6.0-alpha — 2026-12-15

Added manual mobile build scripts, ARM64 APK structure check, Xcode-only preset, launcher scrolling, local stage logs and tests. Existing desktop builds remain manual. Preserve upstream notices and inventory.

## 1.6.1-alpha — 2026-12-16

Manual iOS build pipeline and bootstrap, unsigned IPA validation, conservative Metal settings, diagnostic changes, version and tests. Upstream attribution retained.

## 1.6.2-alpha — 2026-12-16

Manual iOS export hardening, IPA validation, optional shader baking, diagnostics and version. Original upstream notices retained.

## 1.7.0-alpha — 2026-12-17

Desktop-first audit: bounded package reads, staging lifetime, script/NPC guards, save synchronization, conservative renderer opt-in, campaign metrics and synthetic regression checks. Upstream attribution retained. No automatic builds.

## 1.8.0-alpha — 2026-12-17

Classic interface foundation: independent menu styles/animation, setup and main menu separation, validated startup save, pause return, persistent audio/subtitles, HUD layout, optional local menu audio and synthetic checks. Original attribution retained. No retail assets or automatic builds.

## 1.8.1-alpha — 2026-12-17

Bounded local classic UI asset/locale bindings, original config schema discovery, manual save slots, read-only inventory and focus navigation. No retail assets added. No automatic builds.
