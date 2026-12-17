# OpenBS 1.8.1 — Classic UI parity preparation

This update extends the interface, not a verified exact recreation. Windows/Linux first; no automated build dispatch and no new binaries.

## Changes
- Three manual save slots plus the existing quicksave; atomic replacement and backups via QuickSaveStore, overwrite confirmation, continue selects latest compatible save. No retail save format support.
- Read-only inventory overview based on existing player state, additional menu focus wrapping.
- Optional bounded local PNG background/icon, TTF/OTF font, converted Ogg Theora video and exact LBF localization bindings. Fallback to independent art and existing English labels.
- UI audit reports original Gui.ini and Difficulty.ini field names, locale and Bink movie filenames. No original media distributed.
- 16 new synthetic checks (8 save slots, 8 asset path/budget), expected 915 total. Not executed.

## Local resource bindings
Create a private folder `classic-ui` in the OpenBioShock Godot user data directory (next to launcher.cfg). It is outside Git. Only use resources from your own authorized installation/extracts. No extractor for original embedded UI textures/fonts or Bink-to-Theora conversion is included. Names are chosen locally, not confirmed retail asset names. The following is an illustrative config; unset entries use fallback.

```ini
[assets]
background="background.png"
font="menu.ttf"
movie="menu.ogv"
icon_Continue="continue.png"

[locale]
archive="Localizedint.lbf"
; exact verified filename|section|property from your local LBF:
; Continue="Example.int|ExampleSection|ExampleProperty"
```

PNG dimensions capped at 4096 for background and 512 for icons; file size budgets and relative path checks apply. The selected OGV loops silently, existing menu audio remains separate. No embedded font/SWF/Bink decoder added. Remove the config to restore default art. Local bindings are reloaded when the menu is opened.

Run the read-only discovery against original game files (do not upload retail data):
```powershell
pwsh -File scripts/inspect.ps1 ui-audit --original-root "PATH_TO_BIOSHOCK"
```

## Remaining work
Original difficulty coefficients and associated mechanics remain unverified; Easy/Hard stay disabled rather than inventing values. Actual original UI texture extraction, menu background mapping, original font mapping, localization mapping for every screen, full inventory and gameplay-controller support remain incomplete. Test on a real installation. Compare screenshots and focus behavior against the original PC release. Manual desktop validation: Actions / OpenBS desktop validation and alpha release / Run workflow on main. Check Windows D3D12 and Vulkan, Linux Vulkan, save/restore across maps and repeated menu returns. Do not equate static code with a working package or exact visual match.
