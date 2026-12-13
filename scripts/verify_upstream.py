#!/usr/bin/env python3
"""Verify a clean upstream snapshot against pinned Git blob IDs and sizes."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SNAPSHOT = ROOT / "third_party" / "deep-sea-runtime"
LOCK = ROOT / "third_party" / "upstream-lock.json"

def git_blob_id(data):
    return hashlib.sha1(f"blob {len(data)}\0".encode("ascii") + data).hexdigest()

def verify(root, manifest):
    expected = {entry["path"]: entry for entry in manifest["files"]}
    actual = {}
    for path in root.rglob("*"):
        if path.is_symlink():
            raise ValueError(f"Unexpected symlink: {path}")
        if path.is_file():
            actual[path.relative_to(root).as_posix()] = path
    missing = sorted(expected.keys() - actual.keys())
    extra = sorted(actual.keys() - expected.keys())
    changed = []
    for name in sorted(expected.keys() & actual.keys()):
        data = actual[name].read_bytes()
        if len(data) != expected[name]["size"] or git_blob_id(data) != expected[name]["sha"]:
            changed.append(name)
    if missing or extra or changed:
        raise ValueError(f"Snapshot mismatch: missing={missing}, extra={extra}, changed={changed}")
    return len(expected)

def main():
    if not SNAPSHOT.is_dir():
        raise SystemExit("Source snapshot is absent. Run scripts/import_upstream.py first.")
    manifest = json.loads(LOCK.read_text(encoding="utf-8"))
    try:
        count = verify(SNAPSHOT, manifest)
    except ValueError as exc:
        raise SystemExit(str(exc))
    print(f"Verified {count} source files at {manifest['revision']}")

if __name__ == "__main__":
    main()
