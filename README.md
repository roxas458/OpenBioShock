# OpenBioShock

An independent open-source engine reimplementation project for the original BioShock (2007), maintained by [roxas458](https://github.com/roxas458).

**0.3.0-alpha — native engine integration and experimental Windows build preparation.**

OpenBioShock builds on [Deep Sea Runtime](https://github.com/FrostySL/deep-sea-runtime), GPL-3.0-only. The complete pinned upstream source is now vendored under `third_party/deep-sea-runtime/`, preserving its original license and notices, without importing upstream Git history. See [AUTHORS.md](AUTHORS.md), [THIRD_PARTY.md](THIRD_PARTY.md) and [architecture](docs/ARCHITECTURE.md).

## Windows x64

Requirements: Python 3, .NET 10 SDK, PowerShell 7.2+, Git.

```powershell
python scripts/verify_upstream.py
pwsh -File scripts/validate-windows.ps1
pwsh -File scripts/package-windows.ps1
```

The packaging wrapper uses a separate temporary source tree so the pristine upstream snapshot remains unchanged. It applies the OpenBioShock project name and release-document branding, retains upstream copyright, and runs upstream's native Godot Windows export and package audit. Internal assembly names and the executable name remain DeepSeaRuntime for compatibility. The package is unsigned and experimental; the first export is not yet confirmed.

The earlier Windows integration run [49140124955](https://github.com/roxas458/OpenBioShock/actions/runs/49140124955) compiled the inspector, core, package readers, Godot adapter and tests; 564 synthetic tests passed. This does not establish full gameplay compatibility.

Original BioShock (2007) data must be provided separately from a legal local installation. No proprietary game data or source is distributed here. OpenBioShock is an unofficial project, not affiliated with the game rights holders.

## License

GPL-3.0. See [LICENSE](LICENSE). Upstream copyright and licenses remain in force.
