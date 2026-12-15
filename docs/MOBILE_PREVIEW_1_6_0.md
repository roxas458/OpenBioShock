# OpenBS 1.6.0 — first experimental mobile build preparation

**No build has been dispatched.** Android CI is manual-only and distinct from desktop CI. It uses Linux x64, pinned Godot 4.7.2 .NET editor/templates, .NET 10 SDK, JDK 17 and Android SDK platform 35/build-tools 35.0.1/NDK r28b. The prebuilt Godot APK template avoids custom Gradle source changes. The first run will compile desktop code and run pure tests, then attempt ARM64 debug export. The Android exporter and managed mobile runtime still need actual validation; any missing workload/runtime pack must be diagnosed from the first run.

## Android
GitHub Actions > OpenBS Android ARM64 experimental preview > Run workflow. Or on Linux x64 with the required SDK/JDK already installed run pwsh ./scripts/package-android.ps1 from a clean checkout. The script isolates editor settings and source snapshot, downloads hash-pinned templates, debug signs, checks APK signature with apksigner and validates native ELF ABI and archive structure. It does not install or run the game. Outputs are intended under artifacts/mobile, including versioned APK, checksum, revision and notices. No release publication. The per-run temporary debug key is not stable; later upgrades require matching signing key (do not uninstall without backing up game data and saves). This is a private experimental distribution path, not Play Store readiness.

## iOS
On a Mac install matching Godot .NET editor/templates, .NET 10 and required iOS workloads, Xcode and Apple team configuration. Set GODOT_MONO and OPENBS_APPLE_TEAM_ID locally, run bash scripts/export-ios-project.sh. The project-only export option requests Xcode project, not IPA; signing is local. No macOS runner or credentials configured and no Xcode project generated yet.

## Device checklist
1. Install the verified debug APK on a compatible ARM64 test device; capture Android logcat during launch. Test launcher scrolling, safe area and rotation.
2. Select ZIP of your legally obtained original BioShock Content directory; check cancel/retry and validate preflight. Existing import remains separate.
3. Start campaign and verify first map, HUD, movement, audio, pause, save/load, suspend/resume and fallback movie handling.
4. Collect user://diagnostics/mobile-preview.log and .previous (bounded 256 KiB rotation) plus local device logs after removing personal paths. Stage logs are not crash dumps, do not contain original assets, and are not uploaded automatically.

## Open blockers
No actual mobile compile, device run, APK, IPA or Xcode export yet. Godot mobile C# export remains experimental. Full AOT/linker audit, original Bink playback, runtime ETC2/ASTC encoding, native file-provider behavior, GPU recovery and device performance remain unresolved. Six new synthetic tests are registered, not executed.
