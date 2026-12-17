# Third-party source registry

Deep Sea Runtime — FrostySL and upstream contributors, GPL-3.0-only.
Source: https://github.com/FrostySL/deep-sea-runtime
Pinned revision: `46f6b0f4dda7e93ba24b7661c801ba22e675e71c`; tree: `b53b423aa0cd1c64c2205046b7c5be4fc16400de`.

The full 337-file snapshot was imported unchanged in [0.3.0](https://github.com/roxas458/OpenBioShock/tree/dc8480a9d4b32630108c1d16db24f6d8257959ad/third_party/deep-sea-runtime). In 0.3.2 it is moved into the main project structure. The original README, policies and inactive workflows are preserved in [upstream metadata](third_party/deep-sea-runtime-metadata/). No upstream Git history is copied into main. All original copyright notices and licenses remain in force.

The [source lock](third_party/upstream-lock.json) and [layout map](third_party/upstream-layout.json) document every moved file; modified files are recorded in [MODIFICATIONS.md](MODIFICATIONS.md). The root LICENSE is the exact upstream GPL license. See [AUTHORS.md](AUTHORS.md). Internal namespaces retain upstream identities.

MoonSharp 2.0.0 — Marco Mastropaolo and contributors, BSD 3-Clause. Pinned NuGet dependency for restricted Lua evaluation; source https://github.com/moonsharp-devs/moonsharp/tree/v2.0.0.0, package https://www.nuget.org/packages/MoonSharp/2.0.0. Original license retained in [licenses/MoonSharp.txt](licenses/MoonSharp.txt) and packaged notices. No upstream Git history imported.

The native Rust workspace derives original package format behavior from the existing GPL-3.0-only Deep Sea Runtime / OpenBioShock C# readers. Original attribution and license remain applicable. The initial Rust workspace has no external Cargo dependencies.
