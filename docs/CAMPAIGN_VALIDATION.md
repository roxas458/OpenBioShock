# Campaign compatibility validation

The Windows baseline compiled all five projects and passed 564 synthetic tests at 0.3.2. The export reached PCK verification but failed because 13 legitimate shaders were absent from the hard-coded allowlist. 0.4.0 derives the exact shader inventory from the isolated source tree and verifies each payload; missing, additional and modified shaders are rejected.

Use a legally acquired original BioShock (2007) installation. Set OPENBIOSHOCK_ORIGINAL_ROOT to its root; DEEPSEA_ORIGINAL_ROOT remains compatible.

```powershell
dotnet run --project tools/DeepSea.Inspector -c Release -- campaign-audit
dotnet run --project tools/DeepSea.Inspector -c Release -- campaign-audit --decode-textures
pwsh -File scripts/test.ps1 -Mode WithGameData -Configuration Release
```

The audit visits discovered campaign maps, reports parse failures individually, requires 15 maps for a successful exit, and counts geometry, materials, textures, skeletal models, sound zones, spawn points, scripts and unsupported action classes. It is not a GPU rendering or full gameplay test. No retail data is uploaded or included. Test map transitions, input, animation playback, audio and save/load separately on-device.
