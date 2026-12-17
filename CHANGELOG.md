# Changelog

## 1.8.1-alpha
- Three manual save slots, backup recovery, confirmation and latest compatible continue selection.
- Read-only inventory overview and menu focus wrapping.
- Optional local-only UI font, PNG, OGV and LBF bindings with bounded file reads; UI schema discovery.
- Add 16 synthetic checks. Retail visual/difficulty parity and Windows/Linux manual builds pending.

## 1.8.0-alpha
- Separate installation setup and classic-style main menu with New Game, Continue, Load Game, Options, Credits and Exit.
- Validate saved map and mod compatibility, start new campaigns at Lighthouse, expose current quicksave and backup separately.
- Procedural menu animation and experimental local FSB menu-music discovery; no bundled retail media.
- Restyle pause/HUD/selection panel; add return-to-menu, volume and subtitle preferences.
- Add 17 synthetic checks; full visual fidelity, difficulty parity, save slots, controller gameplay and desktop build validation remain pending.

## 1.7.0-alpha
- Desktop-first stability pass: compact index overflow checks, bounded package metadata and chunk reads, retired map staging and audio cache generation guards.
- Validate NPC coordinates and script dependencies/timing; serialize quicksave access.
- Optional safe graphics on D3D12/Vulkan and additional campaign audit metrics.
- Add 27 synthetic checks; manual desktop build and real retail validation pending.
- Plan original main menu and interface reconstruction for 1.8.0; mobile work deferred.

## 1.6.2-alpha
- Verify official Godot macOS archive pins, correct release repository URL, discover Xcode scheme from project metadata.
- Validate ARM64 device Mach-O load commands and IPA bundle/PCK/version before publishing; add five synthetic Python checks.
- Optional Metal shader baking for manual export, disabled by default; preserve export diagnostics.
- First real iOS compilation still requires manual workflow dispatch; no IPA or device run verified.

## 1.6.1-alpha
- Add manual iOS ARM64 GitHub Actions workflow, pinned macOS Godot .NET bootstrap, iOS workload, Xcode device compile and unsigned IPA structural checks.
- Set iOS 16 minimum for Metal, adaptive resolution default and 30 FPS uncapped target; disable speculative GPU warmup on iOS and gate SDFGI on backend support.
- Validate portable compressed-cache input and log actual backend and adaptive changes.
- Add nine pure regression checks. No build, IPA, signing or device test yet.

## 1.6.0-alpha
- Add manual Android ARM64 workflow with pinned Godot bootstrap, Android SDK checks, desktop compile/tests, debug export, signature and ELF validation, diagnostic artifacts.
- Prepare local iOS Xcode-only export with explicit team ID and matching editor; no signing secrets committed.
- Mobile launcher scrolling and stage diagnostics for import, startup, first map and lifecycle; rotating local logs.
- Add six regression checks. Build and device execution not yet verified.

## 1.5.8-alpha
- Disable optional Lua execution on mobile pending AOT review; desktop unchanged.
- Add optional local OGV sidecar playback with Godot native video player and completion fallback; no native Bink decoder yet.
- Add opt-in precompressed ETC2/ASTC cache loading with GPU capability and payload checks; no runtime encoder.
- Add cancelable mobile ZIP import and free-space check before extraction; reuse extraction buffer.
- Enable memory-gated background map preparation by default on mobile, retain deterministic and opt-out paths.
- Adjust look sensitivity to safe-area width; update mobile export versions and add read-only build readiness script.
- Add 12 synthetic checks; compilation and device tests not run.

## 1.5.7-alpha
- Android native ZIP selection and Godot FileAccess copy into private storage, followed by bounded extraction and original data preflight; iOS Files export option and local archive selection.
- Normalize touch positions and overlay anchors to mobile display safe area; reset on geometry changes and resume.
- Harden managed FSB decoding and prohibit external FFmpeg movie process on Android/iOS; native Bink playback remains unavailable.
- Use source-generated JSON for quicksave state; other AOT paths still need audit.
- Trim decoded package chunks and reset water overlay after resume; no device-loss reconstruction claim.
- Add compression capability policy and 17 synthetic checks; runtime ETC2/ASTC upload remains deferred. No build dispatched.

## 1.5.6-alpha
- Introduce independent multitouch movement/look, jump/crouch, interaction and game-action zones; reset held input on pause, map changes and focus loss.
- Prepare app-private original/remastered data directories, mobile launcher defaults and landscape UI. No external storage bypass or automated game asset import.
- Pause gameplay on mobile suspension; resume only a pause owned by lifecycle handling.
- Bound mobile PCM/embedded audio caches, reduce decode concurrency and optional queue size; no sample truncation.
- Enable ETC2/ASTC Godot import preparation and record future runtime compression preferences; original package textures remain portable RGBA.
- Add experimental manual Android ARM64 and iOS ARM64 export presets; signing and .NET platform toolchains still required.
- Add 19 synthetic checks. No build dispatched or mobile execution verified.

## 1.5.5-alpha
- Configure mobile renderer and Android Vulkan/iOS Metal project overrides; desktop D3D12 unchanged.
- Detect actual rendering method and gate unsupported screen-space lighting/fog features; cap shadowed lights on limited backends.
- Add portable texture decode policy with 256px cap, preserve DXT5n packed channels, skip speculative native upload for portable path, report estimated RGBA payload.
- Optional mobile non-glass gloss-mask sampling reduction; glass, opacity, emissive and normal sampling retained.
- Pace fallback particle simulation at 30 Hz and choose 30 FPS for uncapped Mobile Preview outside deterministic captures.
- Add 16 synthetic checks. Manual-only CI unchanged. No native export or verified energy/performance gains.

## 1.5.4-alpha
- Add opt-in Adaptive resolution mode (50–100%, lower profile ceiling 85%) with sustained frame-time evidence and slow recovery.
- Expose Mobile Preview and Adaptive in launcher; update smoke expectations.
- Generate optional simplified index LODs for eligible decorative static Remastered overlay surfaces; keep original vertex/index/collision data.
- Allow two-instance groups in mobile-preview, reduce fallback particle counts and one water normal sample. Package particle effects, ocean shader and gameplay unchanged.
- Add 16 synthetic checks. Manual-only CI unchanged. Compilation, visual quality and performance unverified.

## 1.5.3-alpha
- Switch desktop CI to manual workflow_dispatch only.
- Opt-in MultiMesh instancing for static decorative Remastered overlay placements with matching mesh/material variant and layers, positive transforms and bounded 8 m cells; exclude sky, skeletal and special materials.
- Compact unused BSP render vertices in Very Low; collision arrays unchanged.
- Mobile-preview uses shorter local-light fade and lower distant ordinary visual pose sampling rate. Optional compact local shadow fade; extended/hero lights retained.
- Add LOD-band groundwork and 17 synthetic checks. No generated LOD meshes or original-campaign actor instancing. Compilation and retail performance unverified.

## 1.5.2-alpha
- Opt-in experimental exact-triangle BSP occluders, capped at 2048 triangles; no physics changes.
- Optional 8 m BSP render grouping instead of the default 12 m for tighter frustum bounds.
- Track speculative texture prewarm references and drop unused cache entries; failed prewarm can retry normally.
- Optional per-factory 512/256 mip cap in Very Low based on estimated VRAM, retaining normal quality defaults.
- Add 14 synthetic checks. Desktop CI and retail validation pending; no mobile export or continuous texture eviction.

## 1.5.1-alpha
- Packaging fix: derive Windows/Linux archive names, artifact paths and package labels from VERSION; preserve exact artifact validation and checksums.
- Add opt-in frame-paced prewarm of eligible original compressed textures for asynchronous campaign transitions; reuse the same material factory when building the scene.
- Limit prewarm to 16 MiB of estimated payload, 120 eligible frame ticks, two uploads per tick and a configurable soft VRAM threshold.
- Perform Very Low BSP render batching in the CPU preparation worker; collision remains unchanged.
- Avoid redundant spatial sound source position assignments.
- Add mobile-preview alias of the existing Very Low desktop render budget; no mobile backend claimed.
- Add 12 synthetic checks; new CI and real gameplay remain pending. No new occlusion system or hard VRAM allocator.

## 1.5.0-alpha
- Correct upstream layout flags for the two opaque shaders changed in 1.4.3; leave the pinned manifest and audit intact.
- Add opt-in single-flight CPU map preparation for campaign transitions with memory admission, generation/ticket validation, and main-thread scene commit.
- Keep startup, debug, quickload and deterministic capture paths synchronous; reject manual map changes during a worker operation.
- Adapt transition PCM cache target to reported memory pressure; guard detached spatial audio nodes.
- Skip static render conversion for empty layouts and evaluate the profile once per layout.
- Add 12 synthetic checks. New CI, retail gameplay and real performance are pending. GPU upload staging and seamless zone streaming are not implemented.

## 1.4.3-alpha
- Confirmed successful 1.4.2 desktop CI and both exported artifacts.
- Compact static mesh render sections in Very Low, retaining original collision indices and material sections.
- Trim retired map decoded chunks without closing packages or invalidating active readers; block pre-trim decodes from repopulating the cache.
- Trim shared PCM LRU to 24 MiB at map transitions; retain hot entries and active stream references.
- Skip unused fragment specular tint/emissive mask sampling in opaque shaders.
- Add process working-set and generation-2 GC count to opt-in profile logs.
- Add 12 synthetic checks; compilation, shader execution and retail performance remain pending.

## 1.4.2-alpha
- Confirmed 1.4.1 Windows/Linux builds, 675 synthetic checks per OS and exported launcher checks.
- Read packages larger than 16 MiB on demand with positional I/O and existing decoded chunk LRU; retain small packages in memory.
- Reuse NPC physics ray query objects; pace distant ordinary loop poses in Very Low without changing AI timesteps.
- Batch eligible opaque BSP geometry within spatial cells, keeping collision and actor identity unchanged.
- Shorten ordinary local light fade in Very Low; preserve long-range and hero lights.
- Key decoded audio by physical sample location and bound total pending playback requests.
- Add 15 synthetic checks. New builds, actual draw-call savings and long retail sessions remain unverified.

## 1.4.1-alpha
- Confirmed 1.4.0 Windows and Linux builds, 664 tests per OS, and exported launcher checks.
- Limit eligible complete power-of-two DXT uploads to 512 pixels in Very Low, preserving compression and mip levels.
- Cache NPC animation intent resolution per rig and bypass repeated exact active clip resolution.
- Retain spatial occlusion targets and bound ray-probe frequency; reset probe state when channels stop.
- Add opt-in periodic frame/CPU timing, draw calls, memory estimates, skipped texture payload and audio metrics.
- Add 11 synthetic checks. Retail data testing and new build results remain pending.

## 1.4.0-alpha
- Corrected 1.3.0 CS1579 JSON array enumeration error.
- Added Very Low profile with no budgeted local/directional shadows, no volumetric fog, bloom or expensive screen effects.
- Added persisted 3D resolution selection with automatic profile scaling.
- Replaced wholesale audio cache clears on capacity with weighted LRU eviction and shared in-flight decoding.
- Added direct channel request sequencing, map generation checks and old channel cleanup.
- Added recent frame-time, estimated VRAM and audio cache diagnostics; reduced periodic HUD updates to 10 Hz.
- Added 13 synthetic checks. New builds, actual performance gains and original campaign audio remain unverified.

## 1.3.0-alpha
- Confirmed 1.2.0 builds and 641 synthetic tests per desktop OS.
- Added restricted static GLB decorative placements and basic PBR materials.
- Added bounded PCM WAV fallback effect overrides.
- Added save_loaded Lua event and ordered mod/version signature checks for quicksaves.
- Added searchable mod metadata inventory and extended SDK schema.
- Added 10 synthetic checks. Native GLB and WAV import, retail testing, and reported performance/audio issues remain unverified/unresolved.

## 1.2.0-alpha
- Confirmed 1.1.0 desktop builds, 627 synthetic tests per OS and launcher smoke tests.
- Added ordered required-mod dependency checks and diagnostic reporting.
- Added opt-in MoonSharp Lua map-load event with limited scalar API and instruction counter.
- Added texture inventory and mod audit commands to the inspector.
- Extended SDK schema, sample Lua mod and model import design.
- Added 14 synthetic checks and MoonSharp package/license verification.
- Actual 1.2.0 compilation, retail mod tests and model import remain pending; Lua is not an OS-level security sandbox.

## 1.1.0-alpha
- Added data-only mod discovery, manifest validation, ordered enablement and conflict reporting.
- Added launcher mod manager and persistent selection.
- Connected PNG texture overrides to the main level material factory with original fallback.
- Added SDK schema, empty example and proposed Lua API documentation; Lua execution remains unimplemented.
- Added 10 synthetic checks. Retail visual tests and new builds remain pending.

## 1.0.0-alpha
- Confirmed 0.9.0 Windows/Linux exports and 617 tests on each platform.
- Added exported headless launcher smoke mode and release gate.
- Default new launcher configurations to original textures and preserve fullscreen.
- Include upstream attribution documents in Windows packages and verify their bytes.
- Added automatic gated prerelease publication with checksums.
- Retail campaign, rendering and audio on actual hardware remain unverified.

## 0.9.0-alpha
- Validated previous Windows and Linux builds: 606 tests per platform.
- Added overflow-safe package table and binary-reader checks.
- Stage map render resources before teardown and free failed detached roots.
- Reject stale transition tickets after quickload and validate additional save fields.
- Guard stale direct audio playback and cap optional pending audio requests.
- Avoid unchanged HUD text assignments and repeated script support lookups.
- Verify Linux .NET runtime bytes and source notices; added 11 regression tests.
- Retail gameplay, full rollback, CPU/GPU measurements and 1.0 acceptance remain pending.

## 0.8.0-alpha
- Added Linux native export preset, isolated packaging, validation and CI.
- Added bounded thread-safe LRU package chunk caching and bounded decompression.
- Limited background audio decode concurrency and logged renderer memory estimates.
- Added resource cache regression tests and mobile feasibility documentation.
- Linux export, mobile builds, retail playtests and measured performance remain unverified.

## 0.7.0-alpha
- Added generation-aware, single-dispatch map transitions and installed-map validation.
- Guarded NPC updates and discarded stale path queue entries.
- Improved mover floor matching, audio reuse and cutscene callback handling.
- Added strict script audit option and synthetic regression tests.
- Retail campaign, all map transitions and performance remain unverified.

## 0.6.0-alpha
- Added persistent launcher graphics/input settings and exit action.
- Added quicksave/load pause controls and HUD supplies.
- Added bounded validated quicksave storage with previous valid backup and recovery.
- Parse destination map before scene teardown; detach outgoing scene immediately.
- Added static script action support counts and synthetic regression tests.
- Real game-data playtesting, key rebinding and full scene-transition recovery remain pending.

## 0.5.0-alpha
- Verified the previous Windows export and 568 passing tests.
- Added optional lighting/reflection budgets and screen-relative mouse input with bounded sensitivity.
- Smoothed native animation blending, improved looping and stale socket cleanup.
- Reduced water refraction distortion at screen edges and simplified Fresnel arithmetic.
- Hardened pickup aim and missing-map handling; added managed heap diagnostics.
- Added synthetic regression tests; rendering performance and retail playtesting remain unverified.

## 0.4.0-alpha
- Corrected the package audit to compare every source shader, including all 23 currently present.
- Added shader inventory regression tests and case-insensitive campaign map discovery.
- Added branded installation environment variables with backward compatibility.
- Added campaign-audit inspector mode and clarified experimental launcher status.
- Real retail-data parsing, animation/input playtests and successful new export remain pending.

## 0.3.2-alpha
- Moved the engine, Godot project, tools, tests and packaging to repository root.
- Renamed the main solution, launcher title, project display name and Windows output names.
- Preserved upstream provenance, licenses and inactive administrative files.
- Added layout audit and root-based Windows compile and package workflows.
- Internal assembly and namespace identities remain unchanged. New build and runtime validation pending.

## 0.3.0-alpha
- Vendored the full 337-file source tree; Windows compile/test workflow succeeded.
- Prepared initial native Windows preview.

## 0.2.0-alpha
- Pinned source and added Windows compile/test orchestration; 564 synthetic tests passed.

## 0.1.0-alpha
- Established project foundation and attribution.
