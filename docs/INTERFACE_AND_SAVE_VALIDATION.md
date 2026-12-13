# Interface and save validation — 0.6.0 Alpha

The 0.5.0 Windows compile and package workflows passed 580 synthetic checks, verified 23 shaders, 91 PCK resources and 200 ZIP files. No retail-data playthrough is recorded.

The launcher now persists quality profile, frame limit, fullscreen, vertical FOV (50–90), and mouse scale (0.1–4). Settings apply when starting from the launcher. No in-game graphics settings or key remapping yet. The pause menu provides quick save/load, and HUD adds supplies.

Quicksave JSON remains compatible with existing valid map saves. The previous valid file is preserved as .bak; missing or corrupt primary files fall back to that copy. Restore requires a map from the installed campaign. Destination map parsing precedes active scene teardown; later scene construction can still fail and is not transactional.

Local test: use legally obtained original BioShock 2007 files, start Welcome, check HUD, pause, save twice, load, transition maps, and verify state. Test all graphics profiles and settings. Back up saves before intentionally corrupting a disposable test copy. Run campaign-audit and WithGameData according to CAMPAIGN_VALIDATION.md. Action support counts are static evidence, not proof of campaign completion. No original retail data is present in public CI.
