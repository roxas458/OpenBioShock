# OpenBS 1.5.3 — geometry preview

CI is manual only. In GitHub Actions select OpenBS desktop validation and alpha release, then Run workflow when a build is desired. No build is requested for this commit.

- OPENBIOSHOCK_STATIC_INSTANCING=1: optional MultiMesh rendering of noninteractive static Remastered overlay placements, using identical mesh/material variant and light layers, positive finite transforms, 8 m origin cells and groups of 3–64. Smaller groups remain individual nodes. Sky and skeletal placements, transparent/special materials and negative transforms remain individual. Original actor nodes and collision remain untouched. Group AABBs may be larger than individual bounds; actual draw call and culling tradeoffs require profiling. This does not optimize the original-only installation via instancing.
- Very Low BSP render-only vertex compaction uses the existing validated dense remapper. Collision data untouched.
- OPENBIOSHOCK_COMPACT_SHADOWS=1: shorter local shadow fade (12 m instead of 18 m) except extended/hero/vista lights. No light deletion.
- OPENBIOSHOCK_RENDER_PROFILE=mobile-preview: ordinary local fade 18 m + 6 m, and distant eligible visual pose sampling roughly 10 Hz beyond 28 m. Original AI/animation clocks and scripted pose exclusions remain. Very Low and higher desktop profiles retain their prior light/pose budgets.
- LOD bands are a pure policy scaffold only; no decimated meshes or automatic LOD switching yet.

Validate manually before use: compare original and Remastered routes with flags off/on, inspect special-lit layers, shadows, normal maps, per-instance transforms and culling near cell boundaries; compare draw calls and CPU/GPU p95. Check scripted NPC movement, camera and dialogue timing. No native mobile build, FPS gain or successful 1.5.3 compilation claimed.
