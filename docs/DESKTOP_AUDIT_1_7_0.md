# OpenBS 1.7.0 — Desktop runtime stability

Desktop Windows x64 and Linux x64 are the priority. Godot 4.7.2 and C#/.NET 10 remain the architecture. Android/iOS code and manual workflows remain intact but are deferred. No Rust workspace. No build dispatched.

## Implemented
- Validate CompactIndex continuation and signed range without overflow; bound package table allocations (1M entries, 128 MiB read cap), skip empty table reads, bound compressed chunk size and check physical offsets. These conservative limits require retail validation.
- Keep an abandoned CPU preparation single-flight until it completes; trim stale/retired map package caches; prevent old chapter audio decodes from repopulating trimmed cache.
- Validate nonfinite NPC coordinates and scripted movement goals; prevent cycles in script wait chains and normalize invalid scheduler delays.
- Serialize in-process quicksave reads and writes, reject invalid cross-platform map names and preserve existing backup replacement.
- Add opt-in safe graphics settings without changing default D3D12/Vulkan or automatically retrying a game crash. On the active backend disable expensive SSAO, SSIL, SSR, SDFGI and volumetric fog, cap shadowed lights; this does not repair driver defects.
- Extend all-map static audit with per-map elapsed time, managed-memory samples and decoded texture payload bytes (not peak RSS/VRAM). 27 new synthetic checks; previous baseline 855 passed on Ubuntu in 1.6.2.

## Manual validation
Run desktop Actions workflow on main, or locally use PowerShell 7:
```powershell
pwsh -File scripts/test.ps1 -Mode UnitOnly -Configuration Release
pwsh -File scripts/inspect.ps1 campaign-audit --original-root "PATH_TO_BIOSHOCK" --decode-textures
pwsh -File scripts/play.ps1 -OriginalRoot "PATH_TO_BIOSHOCK" -Driver vulkan -SafeGraphics
```
On Windows also test `-Driver d3d12` without and with safe graphics. For a packaged build set OPENBIOSHOCK_SAFE_GRAPHICS=1 before launching, unset to restore normal effects. Real retail files must be provided locally; do not commit them. For all 15 campaign maps check static audit, real scene startup, traversal, NPC/script state, repeated transitions, quicksave/reload, audio and memory over time. Do not infer a full campaign playthrough from metadata checks. Windows/Linux artifacts only after successful manual builds. Full code audit, performance benchmarks, driver stability and campaign playthrough remain incomplete.

## Next planned milestone
1.8.0 — Original BioShock Main Menu & Interface Reconstruction. Replace the temporary launcher with a first-launch setup path and a game-style menu: New Game, Continue, Load, Save, Options, Credits and Exit; recreate pause screens, settings, HUD, inventory, interaction prompts and controller navigation. Use original data from the user's local installation where supported, independently recreated layout and code, no redistributing proprietary assets. Preserve access to mod configuration and diagnostics. Verify layout and behavior against the original game before claiming full fidelity.
