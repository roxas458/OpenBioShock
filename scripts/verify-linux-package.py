"""Check Linux preview executable, runtime, exact PCK inventory and notices."""
import importlib.util
import json
import hashlib
import os
import re
import xml.etree.ElementTree as ET
from pathlib import Path
import struct
import sys

spec = importlib.util.spec_from_file_location("pck_verifier", Path(__file__).with_name("verify-windows-package.py"))
pck = importlib.util.module_from_spec(spec)
spec.loader.exec_module(pck)
stage, game = map(Path, sys.argv[1:])
exe = stage / "OpenBioShock.x86_64"
with exe.open("rb") as stream:
    header = stream.read(64)
pck.require(header[:6] == b"\x7fELF\x02\x01" and struct.unpack_from("<H", header, 18)[0] == 62, "Expected Linux ELF x86-64")
pck.require(bool(exe.stat().st_mode & 0o111), "Executable bit missing")
pins = json.loads((game.parent / "toolchain.json").read_text())
version = tuple(map(int, pins["godotVersion"].split(".")[:3]))
pck.check_pck((stage / "OpenBioShock.pck").read_bytes(), game, version)
configs = list(stage.rglob("DeepSea.Game.runtimeconfig.json"))
pck.require(len(configs) == 1, "Missing or ambiguous runtime configuration")
runtime = json.loads(configs[0].read_text())["runtimeOptions"]
pck.require(runtime["tfm"] == "net10.0" and any(f["name"] == "Microsoft.NETCore.App" and f["version"].startswith("10.0.") for f in runtime["includedFrameworks"]), "Expected self-contained .NET 10")
for name in ("DeepSea.Game.dll", "DeepSea.Core.dll", "DeepSea.Packages.dll", "libcoreclr.so"):
    pck.require((configs[0].parent / name).is_file(), f"Missing runtime file: {name}")
for name in ("LICENSE", "AUTHORS.md", "THIRD_PARTY.md", "MODIFICATIONS.md", "README-RELEASE.txt", "notices/GODOT.txt", "notices/DOTNET-LICENSE.txt", "notices/DOTNET-THIRD-PARTY-NOTICES.txt"):
    pck.require((stage / name).stat().st_size > 0, f"Missing notice: {name}")
# Verify runtime input bytes, rather than only testing for a few filenames.
framework, = runtime["includedFrameworks"]
nuget = Path(os.environ.get("NUGET_PACKAGES", pck.ROOT / "tmp/toolchain/packages"))
pack = nuget / "microsoft.netcore.app.runtime.linux-x64" / framework["version"]
def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").digest()
for entry in ET.parse(pack / "data/RuntimeList.xml").getroot().findall("File"):
    source = pack / entry.attrib["Path"]
    target = configs[0].parent / source.name
    pck.require(target.is_file() and digest(target) == digest(source), f"Runtime input mismatch: {source.name}")
pck.require(digest(configs[0].parent / "MoonSharp.Interpreter.dll") == digest(nuget / "moonsharp/2.0.0/lib/netstandard1.6/MoonSharp.Interpreter.dll"), "MoonSharp runtime mismatch")
pck.require(digest(stage / "notices/MOONSHARP.txt") == digest(game.parent / "licenses/MoonSharp.txt"), "MoonSharp license mismatch")
for name in ("LICENSE", "AUTHORS.md", "THIRD_PARTY.md", "MODIFICATIONS.md"):
    pck.require(digest(stage / name) == digest(game.parent / name), f"Source notice mismatch: {name}")
for name in ("LICENSE", "THIRD-PARTY-NOTICES"):
    pck.require(digest(stage / f"notices/DOTNET-{name}.txt") == digest(pack / f"{name}.TXT"), f".NET notice mismatch: {name}")
readme = (stage / "README-RELEASE.txt").read_text()
pck.require(re.search(r"Source for this build: [^\n]*[0-9a-f]{40}\b", readme), "Missing source revision")
for path in stage.rglob("*"):
    pck.require(not path.is_symlink() and path.suffix.lower() not in {".bsm", ".blk", ".bdc", ".fsb", ".bik", ".ibf", ".u"}, f"Unexpected retail resource or link: {path.name}")
print("Linux ELF, runtime, PCK and notice checks passed.")
