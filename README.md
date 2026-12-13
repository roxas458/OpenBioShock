# OpenBioShock

An independent open-source BioShock (2007) engine project, maintained by [roxas458](https://github.com/roxas458), based on the GPL-3.0-only [Deep Sea Runtime](https://github.com/FrostySL/deep-sea-runtime).

**0.3.2-alpha — Repository Restructuring & Engine Rebranding.** This is an experimental engine, not a complete recreation of the campaign.

## Source layout

- `src/`: C# engine core and original game resource readers.
- `game/`: Godot .NET project and player.
- `tests/`: upstream synthetic and local-game-data tests.
- `tools/`: package inspector.
- `scripts/`: native builds, launch and Windows packaging.
- `packaging/`: release instructions and dependency notices.
- `third_party/`: upstream provenance, original documentation and source manifest.
- `licenses/`: licensing references.

The source is integrated at the repository root; the original copyright and license remain in force. See [AUTHORS.md](AUTHORS.md), [THIRD_PARTY.md](THIRD_PARTY.md) and [MODIFICATIONS.md](MODIFICATIONS.md).

## Build and test

Install .NET 10 SDK, Python 3, PowerShell 7.2+, and Git.

```powershell
python scripts/verify_upstream.py
dotnet build OpenBioShock.sln -c Release
pwsh -File scripts/test.ps1 -Mode UnitOnly -Configuration Release
pwsh -File scripts/bootstrap.ps1
pwsh -File scripts/build.ps1
```

On Windows x64, create the experimental player with `pwsh -File scripts/package-windows.ps1`. The output is `artifacts/preview/OpenBioShock-0.3.2-alpha-windows-x64.zip` plus its SHA-256. Extract the entire archive and run OpenBioShock.exe. A successful export of this revision is not yet confirmed.

Use your own legally acquired original BioShock (2007) installation; game files are not included. With the local installation configured via `DEEPSEA_ORIGINAL_ROOT`, run `pwsh -File scripts/test.ps1 -Mode WithGameData -Configuration Release`.

The earlier 0.3.0 Windows compile/test workflow succeeded; the 0.2.0 baseline recorded 564 synthetic tests passing. New revision results are tracked in Actions. Internal DeepSea assembly and namespace identities are intentionally retained in this stage for Godot and save compatibility.

Unofficial project; no affiliation with 2K or Take-Two. Licensed under GPL-3.0-only; see [LICENSE](LICENSE).
