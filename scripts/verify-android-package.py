#!/usr/bin/env python3
"""Check basic ARM64 APK structure. Does not verify device execution."""
import sys
import zipfile
from pathlib import Path

def inspect_apk(path):
    with zipfile.ZipFile(path) as apk:
        names=apk.namelist()
        if len(names)!=len(set(names)):
            raise ValueError("Duplicate APK entries")
        if "AndroidManifest.xml" not in names or not any(n.startswith("classes") and n.endswith(".dex") for n in names):
            raise ValueError("Missing Android manifest or DEX")
        libs=[n for n in names if n.startswith("lib/") and n.endswith(".so")]
        if not libs or any(not n.startswith("lib/arm64-v8a/") for n in libs):
            raise ValueError("Expected ARM64-only native libraries")
        for name in libs:
            with apk.open(name) as stream:
                header=stream.read(20)
            if len(header)<20 or header[:4]!=b"\x7fELF" or header[4]!=2 or header[5]!=1 or int.from_bytes(header[18:20],"little")!=183:
                raise ValueError("Non-AArch64 native library: "+name)
        if any(n.lower().endswith((".bsm",".bdc",".fsb",".bik",".ibf")) for n in names):
            raise ValueError("Unexpected original retail game asset in APK")
        print(f"APK structure OK: {len(libs)} AArch64 native libraries; {Path(path).stat().st_size} bytes")
        print("Signature verified separately by apksigner. Managed runtime and game launch require further validation.")

if __name__=="__main__":
    inspect_apk(sys.argv[1])
