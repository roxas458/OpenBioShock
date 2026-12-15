# OpenBS 1.4.2 CPU optimization and archive streaming

## Baseline
1.4.1 passed 675 tests on each desktop OS, both audited exports and headless launcher checks: https://github.com/roxas458/OpenBioShock/actions/runs/49448086969.

## Changes and trade-offs
- Packages over 16 MiB use read-only positional file I/O instead of retaining the entire physical file in a managed byte array. Small files stay in memory. Compressed packages retain the existing 256-chunk decoded cache. Tables, requested payloads, decoded textures and Godot scene resources still allocate memory. The file handle follows the lifetime of the package via SafeFileHandle; it is not deterministic disposal at map unload. Use immutable installed files during play. More random disk I/O may increase load times on slow storage.
- NPC sight and ground ray query objects are reused. Existing ray casts, AI time steps, collision rules and distance activation logic remain. Very Low paces visual sampling of ordinary loop animations at about 15 Hz beyond 18 metres; blending and non-loop animations still update normally. Scripted actors, scripted movement, locks and non-locomotion intents are excluded. This may produce visibly less smooth distant poses.
- Very Low batches eligible standard opaque architecture in 12 metre spatial cells, with vertex/index caps. Original collision triangles, actor registration, transparent and animated material paths remain unmodified. Geometry outside a single cell is not batched. Godot still performs normal frustum culling; batching can coarsen culling within a cell and temporarily allocate merged CPU arrays. No new occlusion system or guaranteed draw-call improvement.
- Ordinary short-range lights in Very Low fade from 22 metres over 8 metres; long-range/hero lights are excluded. Visual differences are possible.
- Audio uses bank path and sample offset/size for cache identity and caps pending playback at 128 (optional threshold 64); tracked failures receive their callback. Under overload some sounds may be dropped. This is not a complete fix for all audio glitches.

## Long-session local validation
Use the original BioShock 2007 files, no mods or Remastered. Compare 1.4.1 and 1.4.2 on the same machine and settings. Enable OPENBIOSHOCK_PROFILE_LOG=1 before launching, as in PERFORMANCE_1_4_1.md. Record load time, frame mean/P95, draw calls, managed heap, VRAM estimate and OS process memory/handle counts. Compare both Very Low and Balanced. Test repeated map transitions, quicksave/load, nearby and distant NPC animation, stairs/ground contact, lighting, ambience and dialogue. Run at least 30 minutes per build and repeat a transition loop, recording memory trend and audio drops. Review logs before sharing; do not upload commercial assets.

Synthetic tests cover file-backed and memory reads, range checks, concurrent positional reads, compressed/uncompressed package fixtures, pose pacing and BSP merge indices. No retail data or long real-game session is included in CI. Full world streaming, actual CPU/RAM savings, draw-call reduction and campaign stability remain unverified.
