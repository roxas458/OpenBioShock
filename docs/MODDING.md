# Modding OpenBS

OpenBS 1.1.0 introduces experimental PNG replacements for decoded textures in the main level material factory. The original BioShock 2007 installation is required; Remastered visuals remain optional. Mods are stored under user://mods and can be opened from Manage mods in the launcher. Each folder needs mod.json.

See [SDK](../sdk/README.md) for the manifest, example and proposed Lua API. The renderer falls back to original/selected overlay textures when a replacement cannot be loaded. Conflicts are reported in the manager (up to eight messages shown); last enabled mod wins. The manager preserves order in launcher.cfg. Only the main level material factory is connected, not every independent rendering path. Existing texture decode is not skipped; there is no claimed memory saving.

Synthetic tests cover discovery, unsafe paths, duplicate IDs, ordering, conflicts and PNG header limits. The existing exported launcher smoke test checks basic startup but not rendering a retail texture replacement. Real-game visual tests, models, map/quest authoring and Lua execution remain pending.
