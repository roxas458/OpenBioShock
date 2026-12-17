# OpenBS 1.8.0 — Classic interface foundation

The original 2007 PC release, not Remastered, is the functional reference. Original retail assets remain external to the repository. References for manual comparison: https://www.mobygames.com/game/29886/bioshock/screenshots/windows/249122/ and https://bioshock.fandom.com/wiki/BioShock_Game_Options.

## Implemented in source
- Normal launch goes to a setup screen if the installation fails preflight, otherwise a separate Art Deco-inspired main menu. Existing setup, graphics, input options and mod manager remain accessible through Options.
- Continue resolves the latest valid OpenBS quicksave (including fallback backup), verifies installed map and mod signature, and starts with its saved state. Load Game exposes the exact current quicksave and backup separately. Retail saves and arbitrary save slots are not supported.
- New Game starts at 0-Lighthouse.bsm with the existing campaign loadout. Difficulty screen exposes only the current Medium baseline; Easy and Hard are explicitly disabled pending original difficulty data/behavior.
- Original procedural underwater skyline illustration and 24 Hz animation; not the original menu background or exact visual reconstruction.
- Experimental local music lookup: only one unambiguous FSB sample matching an explicit menu name, decoded for at most 60 seconds with the existing decoder. No known retail sample has yet been validated; silent fallback. No music file distributed.
- Main/pause menu use native Godot controls and focus navigation; gamepad menu navigation requires physical testing. No new gameplay-controller bindings.
- Pause screen, confirmation before returning to the main menu, audio shutdown and scene reload. Existing quicksave/load callbacks retained. Options include persistent master volume and subtitles; graphic and input configuration remains in setup. Master volume is multiplied with the scene's audio fade instead of replacing it.
- HUD upper-left vitals, framed current selection list, existing objective, subtitle and notification paths. No claim of exact original textures, fonts, icons, wheel, inventory, or localization parity.
- 17 additional synthetic checks, expected total 899 (855 verified in 1.6.2 plus 27 in 1.7.0 plus 17 in 1.8.0). Compilation and runtime validation for 1.7.0/1.8.0 remain pending. Desktop and mobile workflows remain manual; mobile work deferred.

## Acceptance checklist before claiming fidelity
Verify first setup and subsequent launches, keyboard/mouse/controller focus and back navigation, UI scaling at 4:3/16:9/ultrawide, New Game at Lighthouse, cross-map Continue/Load, mod mismatch and corrupted saves, Pause/Resume, returning to menu repeatedly without old audio/scene references, volume persistence/fades and subtitle toggle, existing HUD selection and notifications, and menu music identification against a local original installation. Compare screenshot and timing against original release; recreate original UI artwork through authorized local asset extraction rather than bundling it. Add original difficulty data, full save slots, original menu background/music mapping, complete inventory and settings, original localized strings and UI texture binding. No performance or campaign completion claim.

## Next milestone
1.8.1 — Classic UI Parity & Desktop Validation: actual Windows/Linux manual compile, fix real errors, compare original UI using retail files, identify menu music, implement remaining difficulty and save-slot behavior, complete visual and input parity.
