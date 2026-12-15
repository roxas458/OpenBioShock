# OpenBS 1.5.5 — mobile renderer preparation

CI remains manual-only. No build was requested or dispatched.

## Backend
The project explicitly requests Mobile on mobile devices, Vulkan on Android and Metal on iOS. Windows remains D3D12. Actual renderer and driver are logged, and limited backends disable unsupported SSAO, SSIL, SSR, SDFGI and volumetric fog in the main environment and cap ordinary shadowed lights at four. Other environment paths and shader features still need an audit. Desktop diagnostic launch: OpenBioShock.exe --rendering-method mobile --rendering-driver vulkan (driver/template permitting). The launcher graphics profile is not a renderer switch; the rendering backend must be selected at process startup. See Godot ProjectSettings and command line documentation.

## Textures
On Android/iOS, or OPENBIOSHOCK_PORTABLE_TEXTURES=1, use a conservative uncompressed RGBA fallback rather than assuming BC/DXT GPU support. For valid complete DXT chains select the existing compressed mip tail before decoding, retaining packed DXT5n channels and mipmaps when available. Cap maximum dimension at 256, preserve aspect ratio, do not upscale. For incomplete/non-DXT inputs the original decode can still allocate a larger temporary image before resizing. PNG overrides also resize after decode. Disable speculative DXT warmup for portable textures. Log cumulative estimated RGBA mip payload, not measured VRAM. RGBA may use more VRAM than BC textures even at the same resolution; this is a compatibility fallback, not ETC2/ASTC transcoding or guaranteed memory reduction. No global memory limit or native texture capability query.

## Visual and power budget
Mobile Preview/limited backends skip an optional gloss-mask sample for ordinary transparent materials, preserving glass-specific shading, opacity, normal maps and emission. Mobile Preview fallback particles use 30 Hz fixed sampling; authored package emitters unchanged. An uncapped mobile session uses 30 FPS by default except timed captures/playtests. Explicit 30/60/120/144 caps remain honored. Lower load is a goal, not measured energy savings.

## Validation pending
Compile desktop and validate Forward+ and Mobile renderer variants manually. Inspect transparent surfaces, texture channels/mips, water, particles, scripts, capture parity, actual VRAM and frame times. Validate Android .NET export, iOS signing/toolchain, original-data file access, touch controls, lifecycle, audio/native codecs and driver-specific shader behavior on real devices. No APK/IPA or tested mobile support is claimed.
