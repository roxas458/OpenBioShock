# OpenBS SDK — 1.2.0 Alpha

This is a data-only SDK foundation for OpenBioShock, not a finished level editor or executable scripting SDK. Copy the example directory into the player user data's mods directory, using Manage mods > Open folder. Add your own PNG textures and edit mod.json.

The manifest schema is mod.schema.json. Example syntax (placeholder resource name, not a verified retail texture):

```json
{
  "schema": 1,
  "id": "my.texture-pack",
  "name": "My Texture Pack",
  "version": "1.0.0",
  "textures": {
    "ExamplePackage.ExampleGroup.ExampleTexture": "textures/example.png"
  }
}
```

Use the exact original decoded texture FullName, not a material name or filename. Matches are case-insensitive. Only PNG paths relative to the mod folder are accepted. Maximum 4096 pixels per dimension, 32 MiB encoded PNG, 512 texture targets per manifest. Linked paths, duplicate mod IDs, traversal and invalid headers are rejected at discovery. Use trusted mods and do not modify their files while playing. PNG decoding still depends on Godot. DXT5n packed normal maps are excluded; other special-purpose maps can require channel-specific semantics. Unknown texture names have no effect.

Open the manager, enable mods and move them up/down. Later entries win conflicts; restart the game to change the active plan. The original game files are never overwritten. Mods are off until enabled. Command-line starts currently bypass the launcher mod selection.

## Dependencies and Lua API v1

Optional manifest fields: "requires": ["base.mod"] and "on_map_loaded": "scripts/map.lua". Required mods must be enabled earlier in the load order; missing dependencies, cycles and incorrect ordering skip dependent mods. There is no auto-enable, download or version-range solver.

Example Lua script:

```lua
if openbs_api_version == 1 then
    return "Loaded " .. openbs_map .. " for " .. openbs_mod_id
end
```

Each map load creates a fresh MoonSharp interpreter for each active script (at most 32 active mods considered). Only scalar globals openbs_api_version, openbs_event, openbs_map and openbs_mod_id are exposed. A string of up to 256 characters or nil may be returned. No standard modules or CLR objects are exposed. Lua is off by default and requires explicitly enabling trusted scripts for the current launcher session. Source size is limited to 64 KiB; one coroutine resume with an instruction counter is permitted. This is in-process restriction, not a verified security sandbox: memory exhaustion, interpreter bugs and other resource risks are not ruled out. Only use trusted scripts. No persistent state, gameplay mutation or general-purpose native plugin loading.

## Resource inspection

```sh
dotnet run --project tools/DeepSea.Inspector -c Release -- list-textures --map 1-Welcome.bsm --original-root PATH
dotnet run --project tools/DeepSea.Inspector -c Release -- mod-audit --mods-root PATH --enabled base.mod,my.mod
```

The texture list includes full names, dimensions, format and export reference; it does not redistribute assets. Mod audit reports active IDs, dependency failures and texture conflicts. Model import remains a planned feature; see MODEL_IMPORT.md. Do not distribute commercial BioShock assets.
