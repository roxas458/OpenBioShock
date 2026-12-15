# OpenBS 1.5.2 — visibility and residency

The default path preserves the previous profile and frustum behavior. Experimental desktop flags:
- OPENBIOSHOCK_OCCLUSION=1: generate at most 2048 exact triangles from visible, double-sided, ordinary opaque static architecture. No collision proxies or guessed boxes. Disable for mods; enable viewport occlusion only when an occluder exists.
- OPENBIOSHOCK_FINE_BSP=1: use 8 m instead of 12 m cells in Very Low/mobile-preview batching. Only surfaces entirely inside a cell are combined; no physics or actor changes.
- OPENBIOSHOCK_ADAPTIVE_MIPS=1: select 256 instead of 512 max compressed mip dimension in Very Low/mobile-preview if reported VRAM reaches 85% of the configured soft target. Select once per material factory, including warmup; no live material mutation. Unknown/zero telemetry keeps 512. Higher quality profiles unchanged.

The optional 1.5.1 warmup now marks speculative texture references and removes unclaimed entries after scene construction and runtime setup. Normal material lookup claims entries before returning them. Dropping cache references allows Godot to reclaim unreferenced resources; does not force GPU deallocation or evict live material textures. A speculative failure does not poison future lookup. Existing frame budget is unchanged.

## Validation pending

Compare flags individually and together against default on the same retail scenes. Verify doorways, glass, water, shadows, animated materials, cutscenes, debug and quickload transitions; inspect occlusion buffer and draw calls. Measure CPU overhead, p95 frame time, peak VRAM, texture quality, transition latency. Godot occlusion may cost CPU and does not guarantee improvement. No seamless zone streaming, live VRAM residency allocator or Android/iOS export is provided. Mobile-preview remains a desktop profile.
