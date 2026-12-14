# OpenBioShock 1.0 Alpha acceptance gates

Baseline: 0.9.0 Windows and Linux compilation each passed 617 synthetic tests and both native exports succeeded. 1.0.0-alpha was published, and 1.1.0 passed both exports, 627 synthetic tests per platform and headless launcher smoke tests. 1.2.0 checks are pending. A technical prerelease can be published once build gates pass; retail gameplay gates remain mandatory for claiming campaign playability.

| Gate | Evidence required | Current status |
| --- | --- | --- |
| Windows x64 | Successful compilation, tests and audited export at candidate commit | 1.1.0 passed; 1.2.0-alpha pending |
| Linux x64 | Same, with runtime byte checks | 1.1.0 passed; 1.2.0-alpha pending |
| Exported launcher | Headless launch without retail data; controls initialized and start blocked | 1.1.0 passed; 1.2.0 pending |
| Retail data | Local original BioShock 2007 installation accepted, all 15 expected maps parsed | Not run |
| Scripts | Strict action audit, unresolved actions recorded and evaluated | Not run with retail files |
| Gameplay | Start, player movement, NPCs, audio, scripted sequences, interaction | Not run |
| Map transitions | All authored transitions tested, save/load around transitions | Not run |
| Save recovery | Synthetic checks plus real save roundtrips and backup restoration | Synthetic only |
| Performance | Repeatable FPS, managed/native memory and VRAM observations | No measured gains |
| Distribution | Licenses, upstream attribution and source revision retained; no retail data | Source audit and 0.9.0 exports passed |

Run the following on a local machine with legally acquired original files. Set OPENBIOSHOCK_ORIGINAL_ROOT to the installation root first.

```sh
dotnet run --project tools/DeepSea.Inspector -c Release -- campaign-audit --decode-textures
dotnet run --project tools/DeepSea.Inspector -c Release -- campaign-audit --strict-scripts
pwsh -File scripts/test.ps1 -Mode WithGameData -Configuration Release
```

Record commit, platform, map, reproduction steps, expected and actual behavior. Do not upload retail game assets. A successful static audit is not a playthrough.

## Known tradeoffs

Staging detached render resources before removing the current scene can raise peak memory during transitions. Failed detached roots are freed, but later runtime attachment/initialization is not fully transactional. Audio backlog limiting applies only to optional requests; tracked completion callbacks are not capped. Actual CPU/GPU gains and long-session leaks remain unmeasured. Linux runtime verification is stronger, but not a full inventory comparison equivalent to Windows. Mobile targets remain research.
