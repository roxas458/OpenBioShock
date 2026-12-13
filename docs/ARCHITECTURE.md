# Architecture

The root now holds the integrated C# engine (src/DeepSea.Core), package parsers (src/DeepSea.Packages), Godot player (game/), inspector (tools/) and validation suite (tests/). OpenBioShock.sln is the entry point.

The engine is derived from Deep Sea Runtime; original notices and copyright are retained. The downstream project owns integration and changes, not upstream authorship. The existing assembly and namespace names remain stable until a dedicated migration can verify Godot resource bindings and save compatibility.

Windows x64 and Linux x64 are baseline targets; mobile remains research. Game-data and campaign runtime testing require an original retail installation.
