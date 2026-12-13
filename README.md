# OpenBioShock

An independent open-source engine reimplementation project for the original BioShock (2007), maintained by [roxas458](https://github.com/roxas458).

**Status: 0.1.0-alpha — foundation and upstream integration preparation.** No playable OpenBioShock build is available yet.

The project plans to build on the GPL-3.0-only [Deep Sea Runtime](https://github.com/FrostySL/deep-sea-runtime) engine. This is a separate repository, not a claim of authorship of the upstream engine. See [THIRD_PARTY.md](THIRD_PARTY.md) and [AUTHORS.md](AUTHORS.md).

## Development

- Windows and Linux first; macOS and mobile are research targets.
- C#/.NET 10 and Godot .NET are the initial integration targets inherited from the candidate engine.
- Original BioShock (2007) data must be provided by a legally acquired local installation. No proprietary game data or source is distributed here.
- Upstream source imports are pinned, preserve notices and do not import Git history.

Run `python scripts/import_upstream.py` from the repository root to stage the pinned source snapshot in `third_party/deep-sea-runtime`. Review the files and upstream build instructions before committing the import. This does not run or build the upstream code.

OpenBioShock is an unofficial project, not affiliated with the game rights holders.

## License

GPL-3.0. See [LICENSE](LICENSE). Third-party copyright and license notices remain in force.
