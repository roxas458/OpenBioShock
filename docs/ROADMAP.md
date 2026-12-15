# Roadmap

0.3.2: root source restructuring, visible branding, compile and export verification.
Next: validate the Windows artifact, launch with local original game data, then evaluate deeper namespace migration and campaign compatibility.

## 0.9.0 → 1.0 Alpha

Require successful Windows/Linux 0.9.x builds, on-device launch, original game-data audits, and recorded campaign playtests. See [acceptance gates](ALPHA_ACCEPTANCE.md). Do not label full campaign support until evidenced.

## 1.0 Alpha and later

Publish a technical prerelease after automated build and launcher gates. Retail campaign validation remains outstanding. After verified gameplay, OpenBS 1.1 targets a data-only mod manifest and resource overlay foundation, with script API and SDK considered separately.

## 1.1.0 Alpha

Initial data-only texture overlay SDK and launcher manager. Next: verify on retail files, expand resource coverage, add dependency metadata and design a sandboxed scripting API. No complete Lua runtime or map editor yet.

## 1.2.0 Alpha

Ordered dependencies, opt-in Lua map-load event, metadata inspector and SDK examples. Next gates: successful desktop builds, on-device tests with original BioShock (2007), texture replacement and script logs. Model importing remains a design, not an implemented feature. Expand APIs only after validating game state and script resource limits.

## 1.4.0 Alpha

Prioritize real-device Windows/Linux gameplay profiling before further mobile or cooperative features. A user reported lag and audio glitches. Validate Very Low, scaling, audio ordering and long-session memory on original 2007 files; track defects with repeatable evidence.

## 1.4.1 Alpha

Validate compressed texture mip tails, animation lookup caching, spatial occlusion pacing and repeatable profiling before larger runtime changes. Do not equate synthetic tests with actual campaign performance. Mobile and co-op remain deferred until desktop playtesting.

## 1.4.2 Alpha

Initial archive read streaming and bounded render batches, not seamless zone streaming. Verify file-backed reads and long gameplay sessions, including memory trends and audio overload behavior, before expanding the runtime.
