# Downstream modifications

2026-12-14 — OpenBioShock 0.3.0-alpha, maintained by roxas458.

The Deep Sea Runtime source snapshot is unmodified. At packaging time, scripts/package-windows.ps1 creates a temporary copy and makes three narrowly scoped changes:
- Godot project display name: OpenBioShock.
- Release README heading: OpenBioShock experimental preview, based on Deep Sea Runtime.
- Upstream packaging script source-reference string: the exact public OpenBioShock commit containing the pristine source and this wrapper.

The temporary build copy has a local Git commit solely because the original packaging script requires a clean Git checkout. It is not pushed or incorporated in OpenBioShock history. Original code attribution, licensing and dependency notices remain unchanged. Internal assembly and executable names remain upstream names for compatibility.
