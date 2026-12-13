# Initial integration architecture

OpenBioShock owns the orchestration, validation, and future adapters at repository root.
Deep Sea Runtime is an upstream dependency, not a newly authored engine. Its pinned source snapshot is placed at third_party/deep-sea-runtime/ without Git history.

| Layer | Upstream project | Role |
| --- | --- | --- |
| Resources | src/DeepSea.Packages | Package, map, model, texture, animation and audio readers |
| Runtime | src/DeepSea.Core | Core runtime, script and gameplay foundations |
| Presentation | game/DeepSea.Game.csproj | Godot .NET adapter |
| Diagnostics | tools/DeepSea.Inspector | Package inspection |
| Validation | tests/DeepSea.Tests | Synthetic and local-game-data tests |

These are upstream capabilities; OpenBioShock has not yet demonstrated runtime compatibility.
The first baseline uses .NET 10 and Godot 4.7.2 as declared upstream. Do not rename upstream namespaces or redistribute assets before establishing a reproducible build.
New code should live outside the upstream snapshot. Modified upstream files must retain notices, be marked as modified and be documented with dates.

## Validation gates

1. Download pinned source and verify every Git blob ID.
2. Build the inspector and Godot adapter; execute upstream unit suite.
3. Run full Godot import on Windows x64.
4. With a legal local BioShock 2007 installation, run game-data tests and launch a map.
5. Only after these steps, prepare an OpenBioShock-branded export with corresponding source and notices.

Steps 2–5 are not yet confirmed. The Windows workflow only covers steps 1–2.
