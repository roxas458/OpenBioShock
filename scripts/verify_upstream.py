#!/usr/bin/env python3
"""Check all relocated upstream files and explicitly identified downstream edits."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
def load(name):
    return json.loads((ROOT / "third_party" / name).read_text(encoding="utf-8"))
def blob(data):
    return hashlib.sha1(f"blob {len(data)}\0".encode("ascii") + data).hexdigest()
def main():
    lock, layout = load("upstream-lock.json"), load("upstream-layout.json")
    expected = {f["path"]: f for f in lock["files"]}
    entries = layout["files"]
    if lock["revision"] != layout["revision"] or set(expected) != {f["upstream"] for f in entries} or len(entries) != len(expected):
        raise SystemExit("Layout does not match pinned source manifest.")
    if len({f["destination"] for f in entries}) != len(entries):
        raise SystemExit("Duplicate destination.")
    failures, changed = [], []
    for entry in entries:
        path = ROOT / entry["destination"]
        if not path.is_file() or path.is_symlink():
            failures.append(entry["destination"])
            continue
        data = path.read_bytes()
        same = blob(data) == expected[entry["upstream"]]["sha"]
        if entry["modified"]:
            if same:
                failures.append(entry["destination"] + " (expected documented modification)")
            changed.append(entry["destination"])
        elif not same:
            failures.append(entry["destination"])
    if failures:
        raise SystemExit("Upstream audit failed: " + ", ".join(failures))
    print(f"Verified {len(entries)-len(changed)} exact upstream blobs; {len(changed)} documented modified paths (presence checked, contents not hash-verified).")
if __name__ == "__main__":
    main()
