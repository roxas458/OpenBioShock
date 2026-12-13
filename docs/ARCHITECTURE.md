# Integration architecture

OpenBioShock owns orchestration, validation, branding and future adapters at repository root.
Deep Sea Runtime is the upstream engine dependency. All 337 files are vendored unmodified at third_party/deep-sea-runtime/ without Git history.

| Layer | Upstream project | Role |
| --- | --- | --- |
| Resources | src/DeepSea.Packages | Package, map, model, texture, animation and audio readers |
| Runtime | src/DeepSea.Core | Core runtime, script and gameplay foundations |
| Presentation | game/DeepSea.Game.csproj | Godot .NET adapter |
| Diagnostics | tools/DeepSea.Inspector | Package inspection |
| Validation | tests/DeepSea.Tests | Synthetic and local-game-data tests |

The baseline Windows validation completed compilation and 564 synthetic tests. Real game data and campaign parity remain unverified.

## Build boundary

The root packaging script exports a temporary copy of the exact committed upstream tree, applies documented branding and source-reference changes, and delegates to the upstream native Windows export and package verifier. It never pushes a commit. Keep new code outside the pristine snapshot until a deliberate, documented upstream modification is needed.

Windows preview artifacts retain original notices and a public corresponding-source reference. Mobile remains a research target.
