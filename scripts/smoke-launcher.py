"""Run the exported native player without commercial assets and check launcher readiness."""
import os
from pathlib import Path
import subprocess
import sys

exe, log = (Path(arg).resolve() for arg in sys.argv[1:])
log.parent.mkdir(parents=True, exist_ok=True)
log.unlink(missing_ok=True)
env = dict(os.environ)
for key in ("OPENBIOSHOCK_ORIGINAL_ROOT", "OPENBIOSHOCK_REMASTERED_ROOT", "DEEPSEA_ORIGINAL_ROOT", "DEEPSEA_REMASTERED_ROOT"):
    env.pop(key, None)
command = [str(exe), "--headless", "--audio-driver", "Dummy", "--log-file", str(log), "--quit-after", "120", "--", "--launcher-smoke"]
result = subprocess.run(command, cwd=exe.parent, env=env, capture_output=True, timeout=90)
output = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
print(output)
if result.returncode or "OPENBS_LAUNCHER_SMOKE_OK" not in output or "OPENBS_LAUNCHER_SMOKE_FAILED" in output or any(line.startswith(("ERROR:", "SCRIPT ERROR:")) for line in output.splitlines()):
    print(result.stdout.decode(errors="replace"))
    print(result.stderr.decode(errors="replace"), file=sys.stderr)
    raise SystemExit("Exported launcher smoke failed")
print("OpenBS exported launcher smoke passed (headless; no retail resources).")
