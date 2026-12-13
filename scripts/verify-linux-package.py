"""Check Linux preview executable, runtime, exact PCK inventory and notices."""
import importlib.util
import json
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
for path in stage.rglob("*"):
    pck.require(not path.is_symlink() and path.suffix.lower() not in {".bsm", ".blk", ".bdc", ".fsb", ".bik", ".ibf", ".u"}, f"Unexpected retail resource or link: {path.name}")
print("Linux ELF, runtime, PCK and notice checks passed.")
