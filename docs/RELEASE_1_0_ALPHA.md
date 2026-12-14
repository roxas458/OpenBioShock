# OpenBS 1.0.0 Alpha — First Native Campaign Preview

First public experimental release of OpenBioShock (OpenBS), an independent GPL-3.0-only engine reimplementation based on Deep Sea Runtime by FrostySL and upstream contributors. Maintained by roxas458.

## Downloads
- Windows x64: extract the entire ZIP and run OpenBioShock.exe.
- Linux x64: extract the tar.gz and run OpenBioShock.x86_64.
- SHA-256 files verify the corresponding archives.

A legally obtained original BioShock (2007) PC installation is required. No commercial assets are included. Remastered visuals are optional and disabled by default for new configurations. Original data is the target.

The release pipeline requires successful Windows and Linux builds, synthetic tests, exported headless launcher checks and package audits before publication. These checks do **not** establish working retail gameplay, complete map transitions, or completion of the campaign. The previous 0.9.0 baseline passed 617 synthetic tests on each OS.

## Local validation
Choose your original installation in the launcher. Begin with Welcome using original textures. For the opening Lighthouse map, launch with `-- --map 0-Lighthouse.bsm --texture-mode original --run-intro` and set OPENBIOSHOCK_ORIGINAL_ROOT. Use F8/F9 for save/load and F10 to prepare a local diagnostic report. See docs/ALPHA_ACCEPTANCE.md for the full checklist.

Known limitations: full campaign and on-device rendering/audio have not been independently tested; mobile builds and mod loader are not included. Unsigned binaries. Report reproducible problems without uploading copyrighted game files.

Source, upstream attribution and license notices accompany the release. Unofficial project, not affiliated with 2K or Take-Two.
