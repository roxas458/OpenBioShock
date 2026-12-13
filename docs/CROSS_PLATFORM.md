# Cross-platform engine — 0.8.0 Alpha

Windows 0.7.0 compilation passed 601 synthetic tests. Linux x64 adds a Godot native export preset, isolated packaging, ELF/PCK/runtime/notice validation and CI. The Linux export is experimental and not yet verified. Windows packaging retains the existing verifier. Linux verification is not yet a full byte-for-byte archive audit equivalent to Windows.

Run on Linux x64 with .NET 10, PowerShell 7.2+, Python 3, Git, curl and tar:
```sh
pwsh -File scripts/test.ps1 -Mode UnitOnly -Configuration Release
pwsh -File scripts/package-linux.ps1
```
Extract the complete tar.gz and run OpenBioShock.x86_64. Retail data must come from the user's own original installation.

## Mobile feasibility (research only)

Godot C# supports experimental Android/iOS exports; iOS export requires macOS and Xcode. See https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/index.html and https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_ios.html. Verify .NET 10 mobile workloads and pinned Godot template compatibility first. The desktop Forward+ renderer and effects need mobile-specific profiles and feature fallbacks, touch input, lifecycle handling, sandboxed file import, ARM64 testing and signing. No APK, IPA or verified mobile build is produced.

## Resource optimization

LRU limits retained decoded data to 256 chunks (8 MiB payload per package), not total process memory. Independent misses decode outside the cache lock; concurrent misses may duplicate work. Bounded decompression rejects malformed chunks. Audio decoding is limited to two concurrent workers; the waiting queue is not bounded. Renderer memory estimates are logged with managed heap estimates. GPU memory reduction and FPS gains have not been measured.

Run campaign-audit and WithGameData with original local resources, then test scene transitions, saves, sound, renderer and memory on both platforms. No retail data or full campaign execution is available in CI.
