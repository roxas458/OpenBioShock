# OpenBS 1.4.0 — Critical Performance & Audio Optimization

User playtesting reported poor FPS and audio glitches. This release targets plausible causes found in source; it does not assert that the original issue is resolved. The 1.3.0 build failed on both OSes with CS1579 (JsonElement enumeration); the source fix uses EnumerateArray. The last confirmed builds are 1.2.0, with 641 tests per OS.

## Graphics
Very Low sets the local light shadow budget to zero, disables the directional shadows in the level builder, SSAO, SSIL, SSR, SDFGI, bloom and volumetric fog; simple fog remains. Other graphics profiles retain their previous light budgets. Not all independently-created effects or lights are covered. No authored light or game actor is removed by this profile. 3D resolution: Automatic (Very Low 50%, Performance 85%, other profiles 100%) or fixed 100/85/70/50%. HUD stays at the viewport's UI resolution. Godot rendering scale documentation: https://docs.godotengine.org/en/stable/tutorials/3d/resolution_scaling.html. No renderer change from Forward+.

## Audio
Decoded PCM cache: up to 96 entries and 48 MiB payload; embedded streams: up to 64 entries and estimated 24 MiB. Cache eviction removes references rather than disposing streams still potentially playing. This is not a process memory cap. Duplicate pending cache keys share a decode task (two workers maximum). Direct channels reject obsolete asynchronous requests; map generation guards prevent old pending results from playing in the next map. Optional backlog can still drop effects under load; tracked requests are not globally capped. Cache hits, evictions, coalesced requests, dropped requests and active decode count appear in debug telemetry. Audio fidelity remains to be tested; no claim of full elimination of interruptions or repeats.

## Repeatable local test
1. Install original BioShock (2007); do not use Remastered resources or mods for baseline. Extract a complete validated build.
2. Select Very Low, automatic scale, 30 FPS; compare at 70% and 100%, then Performance at 85%. Keep the same window size and map/route. Repeat with no FPS cap to compare throughput.
3. Enable telemetry in F7 debug menu. Record FPS, rolling mean and P95 frame time, slow frames (>33 ms) in the last 120 valid samples, VRAM estimate, and audio cache counters. Take measurements after the same warm-up and movement interval. 50% linear scale renders about 25% of the original 3D pixel count; this does not imply a fourfold FPS increase.
4. Test ambience, radio, footsteps and transitions; rapidly repeat ordinary interactions and check for delayed or duplicated sounds. Save/load, pause/resume and change map. Report any issue using F10; review report before sharing. Repeat with at least two distinct maps and a long session.
5. For source-based all-map diagnostics run campaign-audit and WithGameData using locally owned original files as documented in ALPHA_ACCEPTANCE.md. Do not upload retail data.

No measured FPS, RAM or VRAM reduction, real device audio, full campaign playthrough or 1.4.0 successful build is established by the code changes alone.

## Verified 1.4.0 build results

[Windows/Linux CI](https://github.com/roxas458/OpenBioShock/actions/runs/49431393645) completed successfully, with 664 tests per OS, zero compiler warnings/errors, and both audited exports and headless launcher checks. No retail data or gameplay performance measurements were obtained. See [1.4.1 follow-up](PERFORMANCE_1_4_1.md).
