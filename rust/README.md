# OpenBS Native Rust — 0.1.0 (1.7.0 migration foundation)

This workspace starts the independent native engine. It does not link Godot or .NET. The existing C# engine remains the reference implementation and current desktop player; its root VERSION and all existing export workflows are unchanged.

Requires Rust 1.85 or newer. No external Cargo dependencies in this milestone.

```sh
cargo test --manifest-path rust/Cargo.toml --workspace --locked
cargo run --manifest-path rust/Cargo.toml -p obs-inspect -- header /path/to/level.bsm
cargo run --manifest-path rust/Cargo.toml -p obs-inspect -- metadata /path/to/plain-package.u
cargo run --manifest-path rust/Cargo.toml -p obs-inspect -- scan /path/to/BioShock
```

Header inspection supports original package versions 141/56 and 142/56, including compressed directory bounds. Metadata reading currently supports uncompressed packages only. Compressed directory validation is deliberately not decompression or checksum verification; its virtual size is an upper bound. The parser enforces conservative entry, section and file limits and may reject unusual packages until parity testing establishes their format. The CLI is read-only and scans only direct original Content/Maps BSM files. It does not render levels or run campaign scripts. No retail data included.

18 synthetic tests and a manual Windows/Linux workflow are prepared. No compilation or retail comparison has been executed in this update.

Derived format behavior from Deep Sea Runtime / OpenBioShock C# package readers, under GPL-3.0-only. See root LICENSE, AUTHORS.md and THIRD_PARTY.md.
