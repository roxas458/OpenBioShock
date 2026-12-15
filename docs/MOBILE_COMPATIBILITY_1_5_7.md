# OpenBS 1.5.7 — Advanced Native Mobile Compatibility

Manual CI only. No desktop or mobile build has been dispatched.

## Import
Android requests the Godot native FileDialog (filesystem mode) for a ZIP archive. The selected path or granted content URI is read using Godot FileAccess and copied in bounded chunks into app-private storage. iOS export enables the Files app setting; copy a ZIP into the app's Documents area, then select it through the local userdata picker, or place the Content directory in game-data/original. Actual provider URI behavior and iOS exported folder layout need device validation.
The archive must contain Content/ or one enclosing folder followed by Content/. Extract only regular files in Content, skip outside entries, reject traversal paths and duplicate file targets. Maximum archive 24 GiB, maximum expansion 32 GiB, maximum 50,000 entries. Stage in a new uniquely named directory, validate via InstallPreflight before selecting, do not overwrite previous import. Temporary archive requires extra free disk space. Interrupted imports may leave orphan staging files after process death. No permission bypass or retail game assets bundled.

## Media/AOT
The original PCM/IMA FSB decoder is managed C# and has no external executable dependency. Validate offset, channels, rate and length; bound single mobile decoded payload to 64 MiB. No new codecs or tested ARM64 binary.
Bink currently uses desktop FFmpeg processes. Mobile skips the unsupported external process and uses the existing movie failure path. Native in-process Bink and movie audio are not implemented. Quicksave uses source-generated System.Text.Json metadata to reduce reflection dependency; other serializer call sites, MoonSharp, native codecs and full iOS AOT/linker compatibility are not verified.

## Rendering and lifecycle
Safe-area rectangles from DisplayServer are normalized against physical screen size and applied to both touch hints and input coordinates. Invalid measurements fall back to full viewport. Insets, orientation, letterboxing and device-specific event mapping still require validation. Resume resets touch/adaptive evidence, resets the existing water overlay and trims decoded package chunks. This does not rebuild lost GPU devices or restore process-death state.
ETC2/ASTC import preparation remains enabled. New pure compression-candidate policy rejects packed normal maps and requires explicit opt-in and verified GPU support; no runtime encoder or GPU format query integrated yet. Keep portable RGBA fallback until verified.

## Export checklist
Use matching Godot .NET editor/templates, SDK and mobile workloads. Validate managed source generation and native dependencies before Android ARM64 build; iOS needs macOS/Xcode, signing and AOT validation. Export version updated to 1.5.7. Test native picker cancellation, content URI access, archive storage space, safe area mapping, pause/resume, saves, audio, movie fallback and shaders on real devices. 17 new pure checks registered; not executed.
