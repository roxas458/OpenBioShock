# OpenBioShock (OpenBS)

An independent open-source BioShock (2007) engine project, maintained by [roxas458](https://github.com/roxas458), based on the GPL-3.0-only [Deep Sea Runtime](https://github.com/FrostySL/deep-sea-runtime).

**1.8.1-alpha — Classic UI Parity Preparation.** This is an experimental engine, not a complete recreation of the campaign.

## Classic interface

1.8.1 adds three manual save slots, inventory overview, menu focus wrapping, optional local UI asset and locale bindings, and original UI schema discovery. Actual retail asset mappings, difficulty parity and desktop runtime validation remain pending. See [1.8.1 setup and validation](docs/CLASSIC_INTERFACE_1_8_1.md).

The 1.8.0 source separates initial installation setup from a classic-inspired main menu, starts New Game at Lighthouse, exposes validated OpenBS saves, adds pause-menu options and return-to-menu, and introduces persistent volume/subtitle settings. This is an initial reconstruction, not exact 2007 visual or functional parity. See [implementation and validation checklist](docs/CLASSIC_INTERFACE_1_8_0.md). No new build dispatched.

## Desktop development

Windows and Linux are the priority. Godot and C# remain the engine foundation. The 1.7.0 source includes bounded package reads, safer asynchronous preparation, NPC/script guards, synchronized quicksave access, optional safe graphics, and expanded campaign audit metrics. See [desktop audit and next UI milestone](docs/DESKTOP_AUDIT_1_7_0.md). Mobile development is deferred; existing mobile code is retained. No build has been dispatched for 1.7.0.

## Performance

1.6.1 prepares a manual macOS iOS ARM64 pipeline for Xcode export and unsigned IPA packaging, with conservative iOS adaptive rendering defaults and backend guards. See [iOS preview](docs/IOS_PREVIEW_1_6_1.md). No build has been dispatched; Apple signing is required for device installation.

1.6.0 prepares a separate manual Android ARM64 debug APK workflow and local iOS Xcode-project export, mobile launcher scrolling and bounded stage logs. See [first mobile preview](docs/MOBILE_PREVIEW_1_6_0.md). No build has been dispatched; no APK or Xcode project exists yet.

1.5.8 adds cancelable staged ZIP import, mobile map preparation under existing memory gates, an optional native Theora sidecar movie path, optional precompressed texture cache, conservative mobile Lua guard and read-only build readiness checks. See [mobile build readiness](docs/MOBILE_BUILD_1_5_8.md). No build dispatched.

1.5.7 adds an experimental native Android ZIP picker and staged data import, iOS Files exposure, safe-area touch mapping, managed FSB guards, source-generated quicksave JSON and explicit mobile Bink fallback. See [mobile compatibility](docs/MOBILE_COMPATIBILITY_1_5_7.md). CI remains manual-only; no mobile export or device validation has been performed.

1.5.6 introduces experimental touch input, app-private original-data roots, mobile lifecycle pause/resume ownership, smaller audio cache and decode budgets, ETC2/ASTC import preparation and manual Android/iOS ARM64 export presets. See [mobile runtime](docs/MOBILE_RUNTIME_1_5_6.md). No native mobile build or runtime validation has been performed; desktop CI remains manual-only.

1.5.5 prepares Godot Mobile Renderer overrides for Android/Vulkan and iOS/Metal, conservative backend feature gates, portable capped RGBA texture fallback, simplified non-glass transparency, mobile fallback-particle pacing and a 30 FPS mobile default when uncapped. See [mobile renderer validation](docs/PERFORMANCE_1_5_5.md). Desktop CI remains manual-only; no mobile export, device test or successful compilation is claimed.

1.5.4 adds an explicit Adaptive resolution option, selectable Mobile Preview, optional generated static-overlay index LODs, smaller mobile instancing groups, reduced fallback particles and cheaper water normal sampling. See [adaptive rendering](docs/PERFORMANCE_1_5_4.md). CI remains manual-only; no 1.5.4 build or retail validation has been run.

1.5.3 adds opt-in spatial MultiMesh instancing for eligible noninteractive Remastered overlay static models, render-only BSP vertex compaction, mobile-preview light and pose tuning, optional shorter shadow fade and a testable LOD-band policy. See [geometry validation](docs/PERFORMANCE_1_5_3.md). CI is manual-only; no 1.5.3 build or retail validation has been run.

1.5.2 adds opt-in Godot occlusion from exact opaque static BSP triangles, an optional finer BSP batch grid, speculative texture cache release and adaptive low-profile mip selection at map boundaries. See [visibility and residency](docs/PERFORMANCE_1_5_2.md). No retail validation or hard VRAM residency cap is claimed.

1.5.1 adds opt-in main-thread incremental compressed texture prewarming, a soft per-frame and estimated VRAM budget, worker BSP batching and a mobile-preview desktop profile alias. See [GPU staging validation](docs/PERFORMANCE_1_5_1.md). Full scene assembly, GPU uploads outside the prewarm subset and real mobile rendering remain unimplemented or synchronous.

1.5.0 introduces opt-in single-flight background CPU preparation for campaign map transitions, memory-pressure admission and adaptive audio cache trimming. Godot scene construction and GPU uploads remain synchronous. See [streaming validation](docs/PERFORMANCE_1_5_0.md). The upstream audit records the two shaders changed in 1.4.3. Retail and CI validation of 1.5.0 remain pending.

1.4.3 compacts eligible static mesh render sections in Very Low, trims retired map chunk caches and chapter PCM cache references, avoids unused opaque shader samples, and adds working-set and GC diagnostics. See [renderer and memory validation](docs/PERFORMANCE_1_4_3.md). Actual retail results remain pending.

1.4.2 adds on-demand reads of large package files, conservative opaque BSP render batching, visual pose pacing for distant NPCs in Very Low, reused physics query objects, shorter ordinary light fade and a bounded audio request backlog. See [CPU and streaming validation](docs/PERFORMANCE_1_4_2.md). This is archive I/O streaming, not seamless world/zone streaming. Real gameplay performance is not measured.

1.4.1 adds optional compressed mip tail uploads in Very Low, NPC animation lookup caching, bounded spatial audio occlusion probes, and opt-in periodic profiling. See [runtime profiling and local test protocol](docs/PERFORMANCE_1_4_1.md). Actual performance and audio fidelity remain unmeasured on retail game data.

Very Low profile, adjustable 3D render scale, weighted LRU audio caches, shared decode tasks, latest-request sequencing and frame timing diagnostics are introduced in 1.4.0. See [performance validation](docs/PERFORMANCE_1_4.md). Actual FPS improvement and retail audio fidelity are not yet measured.

## Modding

Experimental PNG resource overrides, dependency-aware mod order, conflict reporting and an opt-in restricted Lua map event are available in the 1.2.0 source. See [modding documentation](docs/MODDING.md) and [OpenBS SDK](sdk/README.md). Lua runs in-process, not in a verified security sandbox; use trusted scripts only. 1.3.0 adds restricted decorative GLB import, PCM WAV effect overrides, save compatibility signatures and a mod metadata browser. Model replacement and new maps remain unimplemented.

## Source layout

- `src/`: C# engine core and original game resource readers.
- `game/`: Godot .NET project and player.
- `tests/`: upstream synthetic and local-game-data tests.
- `tools/`: package inspector.
- `scripts/`: native builds, launch and Windows packaging.
- `packaging/`: release instructions and dependency notices.
- `third_party/`: upstream provenance, original documentation and source manifest.
- `licenses/`: licensing references.

The source is integrated at the repository root; the original copyright and license remain in force. See [AUTHORS.md](AUTHORS.md), [THIRD_PARTY.md](THIRD_PARTY.md) and [MODIFICATIONS.md](MODIFICATIONS.md).

## Build and test

Install .NET 10 SDK, Python 3, PowerShell 7.2+, and Git.

```powershell
python scripts/verify_upstream.py
dotnet build OpenBioShock.sln -c Release
pwsh -File scripts/test.ps1 -Mode UnitOnly -Configuration Release
pwsh -File scripts/bootstrap.ps1
pwsh -File scripts/build.ps1
```

On Windows x64, create the experimental player with `pwsh -File scripts/package-windows.ps1`. The output is `artifacts/preview/OpenBioShock-<VERSION>-windows-x64.zip` plus its SHA-256. Extract the entire archive and run OpenBioShock.exe. The 0.9.0 Windows and Linux builds passed 617 synthetic tests and both exports succeeded. The 1.0.0-alpha prerelease was published after audited exports and headless launcher checks. 1.1.0 passed 627 synthetic tests on each OS, both audited exports and headless launcher checks. 1.2.0 passed 641 tests per OS and both audited exports. 1.3.0 builds failed with CS1579 in the GLB validator. The iteration error is corrected in 1.4.0; both desktop builds passed 664 tests per OS and launcher checks. 1.4.1 passed 675 synthetic tests per desktop OS and both audited exports. 1.4.2 desktop CI and both exports passed. 1.4.3 failed the upstream audit for two documented shader edits; 1.5.0 corrects the layout metadata. New desktop builds are pending. Retail playability remains unverified.

Latest published experimental downloads: [GitHub Releases](https://github.com/roxas458/OpenBioShock/releases). Remastered visuals are optional and disabled by default in new launcher configurations.

On Linux x64, run `pwsh -File scripts/package-linux.ps1` to produce the experimental tar.gz and checksum. See [1.0 Alpha acceptance gates](docs/ALPHA_ACCEPTANCE.md).

Use your own legally acquired original BioShock (2007) installation; game files are not included. With the local installation configured via `DEEPSEA_ORIGINAL_ROOT`, run `pwsh -File scripts/test.ps1 -Mode WithGameData -Configuration Release`.

The 0.3.2 Windows compile/test workflow recorded 564 passing synthetic tests. Its export failed on an outdated shader inventory; 0.4.0 corrects that verifier. New revision results are tracked in Actions. OPENBIOSHOCK_ORIGINAL_ROOT and OPENBIOSHOCK_REMASTERED_ROOT are now preferred, with legacy variables supported. Internal DeepSea assembly and namespace identities remain stable for Godot and save compatibility.

See [cross-platform build and optimization](docs/CROSS_PLATFORM.md) for experimental Linux packaging and mobile feasibility. See [campaign runtime validation](docs/CAMPAIGN_RUNTIME_VALIDATION.md) for transition, audio and script checks. See [interface and save validation](docs/INTERFACE_AND_SAVE_VALIDATION.md) for new launcher settings and recovery. See [runtime validation](docs/RUNTIME_VALIDATION.md) for graphics profiles and local playtesting. See [campaign validation](docs/CAMPAIGN_VALIDATION.md) for all-map resource and script diagnostics.

Unofficial project; no affiliation with 2K or Take-Two. Licensed under GPL-3.0-only; see [LICENSE](LICENSE).

Packaging uses the single root `VERSION` file on both desktop platforms and in CI. The initial 1.5.1 run passed Windows compilation and 726 synthetic checks but failed Windows artifact upload due to an old hard-coded path; Linux was also labeled with the old version. The corrected build must pass a new CI run before its archives are used.
