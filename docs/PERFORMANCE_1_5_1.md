# OpenBS 1.5.1 — GPU staging preview

Experimental desktop mode: set OPENBIOSHOCK_ASYNC_MAP=1 and OPENBIOSHOCK_GPU_WARMUP=1 before launching. The existing synchronous path remains default. The CPU worker also batches eligible BSP geometry when Very Low is active. Original collision and actor identity remain unchanged.

On the main thread, the destination material factory prewarms complete native DXT textures, skipping mod overrides, oversized or nonmatching payloads. The same factory is reused by the eventual scene builder. A soft 1.5 ms submission loop, 1–2 MiB per frame, two uploads, 16 MiB total and 120 frame limit constrain the prewarm phase. Slow frames skip prewarming. A single upload can overrun the time budget. This is not asynchronous GPU submission, a fence, a guaranteed VRAM bound, or a full texture residency manager. The estimated Godot video memory threshold is 512 MiB by default, configurable via OPENBIOSHOCK_WARMUP_VRAM_MIB (128–16384). Memory pressure ends optional prewarming, not the subsequent scene build. All remaining textures and scene objects still load synchronously; prewarming may prolong a transition and may increase peak memory.

Manual map changes and quickload remain blocked while preparation/prewarming is active. Existing generation/ticket checks prevent stale commits. The old world stays live until the new scene is staged. Existing frustum culling and spatial batching remain; no new occlusion culling is enabled. Occluder extraction, visibility correctness and GPU profiling require a separate validation pass. The mobile-preview render profile is a desktop Very Low alias, not an Android/iOS renderer or export.

## Retail validation (pending)

Compare the same campaign route with the flags off and on, including slow storage and a low-VRAM GPU. Record frame time p95, transition time, prewarm payload, working set and estimated VRAM. Check dynamic lights, materials, scripted sequences, repeated transitions, pause, exits, audio and saves. No performance improvement or retail compatibility is claimed until measured.
