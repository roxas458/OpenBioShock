#!/usr/bin/env python3
"""Read-only checks; never compile, install tools, dispatch CI or export."""
from pathlib import Path
import shutil
import sys
import re
import platform

root=Path(__file__).resolve().parents[1]
version=(root/"VERSION").read_text().strip()
presets=(root/"game/export_presets.cfg").read_text()
workflow=(root/".github/workflows/alpha-release.yml").read_text()
checks={
    "manual CI": "workflow_dispatch:" in workflow and not re.search(r"^  push:",workflow,re.M),
    "Android ARM64": 'architectures/arm64-v8a=true' in presets,
    "Android version": f'version/name="{version}"' in presets,
    "iOS preset": 'platform="iOS"' in presets,
    "source-generated saves": (root/"src/DeepSea.Core/QuickSaveJsonContext.cs").exists(),
}
for name,ok in checks.items(): print(("OK" if ok else "FAIL"),name)
print("Local tool discovery (not validation):")
for tool in ("dotnet","java","adb","godot","godot-mono","xcodebuild"):
    print(tool,shutil.which(tool) or "not found on PATH")
print("Host:",platform.system(),platform.machine())
print("Still required: Godot .NET matching templates, Android SDK/NDK/Java and workloads; macOS/Xcode/signing for iOS; native and AOT dependency audit.")
sys.exit(0 if all(checks.values()) else 1)
