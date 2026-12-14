# OpenBS SDK — 1.1.0 Alpha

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

## Proposed Lua API (not implemented)

A future sandboxed API could provide read-only world queries, lifecycle events, resource lookups and explicitly permitted game-state operations. No Lua VM, native plugin loading or script execution is included in 1.1.0. Models, new maps, quests, dependencies, version constraints and save compatibility signatures remain future work.

Do not distribute commercial BioShock assets. Supply only original or appropriately licensed mod content. The SDK sample manifest intentionally contains no game assets.
