# OpenBS 1.5.0 — streaming preview

Enable the experimental transition path by setting OPENBIOSHOCK_ASYNC_MAP=1 in the environment before launching the player. Default behavior is synchronous. Startup, manual map loading, saves and automated captures use the existing synchronous path. While a worker is preparing a map, manual map changes and quickload are temporarily rejected. The current world stays live until the new scene is staged; this timing change is why the feature is opt-in. The worker reads/decompresses map, model and texture data only; all Godot object creation and GPU uploads stay on the main thread.

One worker per app, one destination at a time. Generation and ticket prevent stale results from committing. Read failures leave the active world intact. The memory gate is heuristic, based on the last GC memory snapshot, not a hard limit on allocations. Unknown or high pressure falls back to the existing synchronous path. A worker cannot be interrupted inside legacy loaders; abandoning observes its faults and drops the result, without accessing scene nodes. No seamless zone streaming, background GPU submission, dynamic VRAM cap, new occlusion renderer or mobile build is implemented.

PCM transition cache target is 24 MiB normally or 12 MiB under reported pressure; active streams and request sequencing remain intact. Existing frustum culling is unchanged. Empty static mesh layouts skip vertex conversion.

## Validation (pending)

Compare 1.4.2 and 1.5.0 on the same retail installation and settings, then compare 1.5.0 with and without the environment flag. Log frame p95, preparation and scene-build time, RAM, estimated VRAM, and audio underruns. Exercise campaign transitions, missing or corrupt destinations, repeated requests, pause, quickload, exit during preparation, audio diaries and cutscenes. Verify script timing and collision. No measured improvement or complete campaign validation is claimed.
