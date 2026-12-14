# OpenBioShock 1.0 Alpha acceptance gates

Baseline: 0.8.0 Windows and Linux compilation each passed 606 synthetic tests, and both native exports succeeded. 0.9.0 includes targeted engine audit changes; its own results are pending.

| Gate | Evidence required | Current status |
| --- | --- | --- |
| Windows x64 | Successful compilation, tests and audited export at candidate commit | 0.8.0 passed; 0.9.0 pending |
| Linux x64 | Same, with runtime byte checks | 0.8.0 passed; 0.9.0 pending |
| Retail data | Local original BioShock 2007 installation accepted, all 15 expected maps parsed | Not run |
| Scripts | Strict action audit, unresolved actions recorded and evaluated | Not run with retail files |
| Gameplay | Start, player movement, NPCs, audio, scripted sequences, interaction | Not run |
| Map transitions | All authored transitions tested, save/load around transitions | Not run |
| Save recovery | Synthetic checks plus real save roundtrips and backup restoration | Synthetic only |
| Performance | Repeatable FPS, managed/native memory and VRAM observations | No measured gains |
| Distribution | Licenses, upstream attribution and source revision retained; no retail data | Source audit and 0.8.0 export passed |

Run the following on a local machine with legally acquired original files. Set OPENBIOSHOCK_ORIGINAL_ROOT to the installation root first.

```sh
dotnet run --project tools/DeepSea.Inspector -c Release -- campaign-audit --decode-textures
dotnet run --project tools/DeepSea.Inspector -c Release -- campaign-audit --strict-scripts
pwsh -File scripts/test.ps1 -Mode WithGameData -Configuration Release
```

Record commit, platform, map, reproduction steps, expected and actual behavior. Do not upload retail game assets. A successful static audit is not a playthrough.

## Known tradeoffs

Staging detached render resources before removing the current scene can raise peak memory during transitions. Failed detached roots are freed, but later runtime attachment/initialization is not fully transactional. Audio backlog limiting applies only to optional requests; tracked completion callbacks are not capped. Actual CPU/GPU gains and long-session leaks remain unmeasured. Linux runtime verification is stronger, but not a full inventory comparison equivalent to Windows. Mobile targets remain research.
