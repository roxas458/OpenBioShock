# Campaign runtime validation — 0.7.0 Alpha

The 0.6.0 Windows workflows passed 590 tests and verified the Windows archive, including 23 shaders. This is build evidence, not retail campaign playability evidence.

0.7.0 adds single-dispatch, world-generation-aware campaign transitions, validation of destinations against installed maps, scenery reading before teardown, stale A* priority entry rejection, invalid NPC update guards, floor-collider precedence for mover carry, audio channel pause reset and finite spatial positions, and sequence generation checks for reentrant cutscene callbacks.

Local validation requires the legally acquired original BioShock (2007) files:
- Run the existing campaign-audit with --decode-textures, and optionally --strict-scripts to fail on unsupported action classes.
- Run the WithGameData test suite.
- Verify every authored transition in the original campaign; save before each, check inventory, player placement, script progression and audio.
- Exercise cutscene completion, repeated transition events, platform movement and NPC navigation.
- Record FPS, memory and logs on the target device.

No original game data is available in public CI. All 15 maps and transitions have not been tested end to end. Scene construction after teardown still lacks complete rollback. No measured performance improvement is claimed.
