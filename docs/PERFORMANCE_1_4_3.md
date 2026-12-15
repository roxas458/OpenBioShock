# OpenBS 1.4.3 — renderer and memory management

This is a desktop optimization increment, not a mobile renderer or a seamless streaming implementation.

- Very Low static mesh sections omit unused vertices only when at least 25% can be removed. The section keeps triangle winding, positions, normals, UVs and material identity. Original collision arrays and skeletal/native rigs remain unchanged. Tighter render bounds may improve existing frustum culling; no new occlusion system is enabled.
- Retired map decoded chunk caches are trimmed only after destination scene staging succeeds; in-flight readers retain their data. No forced disposal of shared Godot objects or forced GC. Native and managed memory release is not guaranteed to be immediate.
- Shared decoded PCM cache trims to 24 MiB on a map change; active streams and story request sequencing are preserved.
- Opaque fragment shaders skip samples only when their outputs are unused. Per-light calculations and material effects remain unchanged.
- Opt-in profile logging adds process working set and GC collection counts; Godot VRAM is an estimate, not physical GPU allocation telemetry.

## Retail validation (not yet run)

Use the same legally acquired BioShock 2007 files, hardware, driver, resolution and graphics settings for both 1.4.2 and 1.4.3. Enable the existing opt-in profiler. Record several repeat runs of the same campaign route and transitions, including a return to a previous map. Compare median and p95 frame time, draw calls, managed heap, working set and estimated video memory after warm-up. Check material appearance, dynamic lights, audio diaries, scripted scenes, doors, collision, saves and reloads. Run at least one extended session and inspect memory after repeated transitions; rising working set alone is not proof of a leak. Capture logs, hardware details, profile and exact build commit.

No measured performance gain, completed retail playthrough, shader rendering validation or mobile compatibility is claimed.
