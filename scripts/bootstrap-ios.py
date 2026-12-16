#!/usr/bin/env python3
"""macOS-only bootstrap of version/hash-pinned official Godot .NET archives."""
import hashlib
import json
import os
from pathlib import Path
import platform
import shutil
import subprocess
import sys
import urllib.request
import zipfile

root=Path(__file__).resolve().parents[1]
pins=json.loads((root/"toolchain.json").read_text())
if platform.system()!="Darwin": sys.exit("macOS required")
cache=root/"tmp"/"ios-toolchain"
cache.mkdir(parents=True,exist_ok=True)
def fetch(spec):
    path=cache/spec["file"]
    if not path.exists():
        temp=path.with_suffix(path.suffix+".part")
        with urllib.request.urlopen(spec["url"],timeout=120) as r, temp.open("wb") as w:
            shutil.copyfileobj(r,w)
        temp.replace(path)
    with path.open("rb") as stream:
        digest=hashlib.file_digest(stream,"sha256").hexdigest()
    if digest!=spec["sha256"]: raise RuntimeError("Archive hash mismatch: "+path.name)
    return path

editor=fetch(pins["engineMac"])
target=cache/"editor"
target.mkdir(exist_ok=True)
subprocess.run(["ditto","-x","-k",str(editor),str(target)],check=True)
candidates=[p for p in target.glob("**/*.app/Contents/MacOS/*") if p.is_file() and p.name.lower()=="godot"]
if len(candidates)!=1: raise RuntimeError("Expected one Godot editor executable")
godot=candidates[0]
if subprocess.check_output([str(godot),"--version"],text=True).strip()!=pins["godotVersion"]:
    raise RuntimeError("Godot version mismatch")
with zipfile.ZipFile(fetch(pins["templates"])) as archive:
    version=archive.read("templates/version.txt").decode().strip()
    if version!="4.7.2.stable.mono": raise RuntimeError("Unexpected template version: "+version)
    dest=Path.home()/"Library/Application Support/Godot/export_templates"/version
    dest.mkdir(parents=True,exist_ok=True)
    for name in ("ios.zip","version.txt"):
        with archive.open("templates/"+name) as src,(dest/name).open("wb") as dst:
            shutil.copyfileobj(src,dst)
if os.environ.get("GITHUB_ENV"):
    with open(os.environ["GITHUB_ENV"],"a") as out: out.write(f"GODOT_MONO={godot}\n")
print("Godot .NET editor and iOS template ready:",godot)
