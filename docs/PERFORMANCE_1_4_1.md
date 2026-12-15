# OpenBS 1.4.1 — Advanced Runtime & Audio Stability

## Verified baseline

1.4.0 completed Windows and Linux builds, 664 synthetic checks per platform, no compiler warnings/errors and both exported launcher smoke tests. 1.4.1 changes have not yet been compiled or run with commercial game data.

## Changes and limits

- Very Low uploads the tail of complete power-of-two DXT mip chains with dimensions at most 512 pixels. It validates the exact chain length, keeps native compression and all remaining mip levels, and records the omitted payload. Other profiles and mod PNG textures are unchanged. Existing retail archive reads/decoding and full CPU byte arrays are not eliminated. Payload omitted is not measured VRAM savings.
- NPC animation intent names are cached per visual and rig; exact active clips skip repeat lookup/decoding. Animation time, AI, skeleton pose evaluation and scripted sequences are not intentionally reduced.
- Spatial channels retain the last occlusion target between probes. First probe is immediate and subsequent probes are paced at about 10 Hz; gain/cutoff smoothing continues on updates. Channel finish/stop clears target and clock. This can delay occlusion response by about 100 ms under stable frame timing. Actual ray count, audible transitions and fidelity need local validation.
- Opt-in periodic profiling measures recent frame deltas and elapsed CPU-side _Process work up to the sample point (not total CPU or GPU time), draw calls, managed heap, VRAM estimate, omitted mip bytes and audio cache statistics. Logs are emitted about every five seconds of process time. No FPS improvement is claimed.

## Retail playtest

Extract the complete 1.4.1 package after CI passes. Set the profile flag in PowerShell in its directory:

```powershell
$env:OPENBIOSHOCK_PROFILE_LOG = "1"
.\OpenBioShock.exe --log-file "$PWD\openbs-profile.log"
```

Select your original BioShock (2007) installation. Disable Remastered and mods. Compare 1.4.0 and 1.4.1 on the same machine, window size, map, route, graphics settings and frame cap. Use 30 FPS with Very Low/Auto for initial stability, then repeat uncapped if measuring maximum throughput. Compare matched samples after warm-up: mean frame time, P95, slow frames, draw calls, managed heap and estimated VRAM. Check image quality, animation transitions, footsteps, radio, ambience, pause/resume, quicksave/load and changes between available maps. Listen for interruptions, repeated clips and delayed occlusion around doors. Repeat after extended gameplay; report reproducible errors through F10 or share a reviewed profiling log, without proprietary resources or private paths. For all-map parser tests see ALPHA_ACCEPTANCE.md.

The automated tests use synthetic mip chains and probe timing, not a graphics device or commercial assets. Actual performance, memory reduction, spatial audio and full campaign stability remain unverified.
