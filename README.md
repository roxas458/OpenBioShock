# OpenBioShock

An independent open-source engine reimplementation project for the original BioShock (2007), maintained by [roxas458](https://github.com/roxas458).

**Status: 0.2.0-alpha — pinned upstream integration and Windows validation preparation.** No playable OpenBioShock build is available yet.

The project uses the GPL-3.0-only [Deep Sea Runtime](https://github.com/FrostySL/deep-sea-runtime) as its initial source dependency. This separate repository does not claim authorship of upstream code. See [THIRD_PARTY.md](THIRD_PARTY.md), [AUTHORS.md](AUTHORS.md) and [architecture](docs/ARCHITECTURE.md).

## Source and Windows validation

Requirements: Python 3, .NET 10 SDK, PowerShell 7.2+, Windows x64.

```powershell
python scripts/import_upstream.py
python scripts/verify_upstream.py
pwsh -File scripts/validate-windows.ps1
```

The importer obtains a pinned source snapshot without Git history. The verifier checks 337 files against their Git blob IDs. Run validation on a clean source snapshot before generating build outputs. The Windows validation workflow can perform these steps automatically. Add `-FullGodot` to the PowerShell wrapper for an editor bootstrap and headless import. Add `-WithGameData` only with a legal local BioShock (2007) installation configured via `DEEPSEA_ORIGINAL_ROOT`.

Source files are fetched on demand; the full upstream snapshot has not been committed to this repository. No successful compile, export or game launch is claimed yet. Windows and Linux are first targets; other platforms remain research targets.

Original game data must be provided separately. No proprietary game data or source is distributed here. OpenBioShock is an unofficial project, not affiliated with the game rights holders.

## License

GPL-3.0. See [LICENSE](LICENSE). Upstream copyright and licenses remain in force.
