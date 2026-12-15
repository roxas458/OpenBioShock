# Runtime validation — 0.5.0 Alpha

The 0.4.0 Windows compile and package workflows passed: 568 synthetic tests, 23 shaders, 91 PCK resources and 200 ZIP files. That artifact has not been playtested with retail data.

## Graphics and input

Optional process environment variables (set before starting the player):
- OPENBIOSHOCK_RENDER_PROFILE: performance (6 shadowed lights, SSR/SSIL/SDFGI disabled), balanced (default, original 12 lights and 64 SSR steps), quality (18 lights and 96 SSR steps). SDFGI is still opt-in via the existing debug lighting mode.
- OPENBIOSHOCK_MOUSE_SCALE: 0.1–4, default 1. Physical screen-relative mouse motion is independent of viewport scaling.

Water refraction distortion fades near screen edges. Animation blends use smoothstep and loop timing is evaluated with double precision. These are unbenchmarked changes. The managed heap log does not measure native memory or VRAM.

## Local original-game validation

1. Download the Windows artifact from the matching successful Actions run, extract the full archive.
2. Select your legal BioShock (2007) installation in OpenBioShock.exe. Start with original textures, balanced graphics and Welcome.
3. Compare camera input, pause/resume, interactions, animations, water and lights. Check the F7 map menu and Lighthouse/Medical separately.
4. Record FPS and heap diagnostics, graphical glitches and any launch errors; do not upload commercial game data.
5. For source-based checks, set OPENBIOSHOCK_ORIGINAL_ROOT and run campaign-audit and the WithGameData suite described in CAMPAIGN_VALIDATION.md.

No retail game files are available to the CI runner. A complete campaign playthrough and measured performance gains are not established.

## 1.4.0

See [performance and audio validation](PERFORMANCE_1_4.md) for updated graphics profiles, diagnostics and the repeatable local test matrix.
