#!/usr/bin/env python3
"""Stage a pinned public source archive without importing Git history."""
import io
import shutil
import stat
import tempfile
import urllib.request
import zipfile
from pathlib import Path, PurePosixPath

REVISION = "46f6b0f4dda7e93ba24b7661c801ba22e675e71c"
URL = f"https://codeload.github.com/FrostySL/deep-sea-runtime/zip/{REVISION}"
ROOT = Path(__file__).resolve().parents[1]
DEST = ROOT / "third_party" / "deep-sea-runtime"
MAX_DOWNLOAD = 128 * 1024 * 1024
MAX_EXTRACTED = 512 * 1024 * 1024

def extract_snapshot(data: bytes, target: Path) -> None:
    with zipfile.ZipFile(io.BytesIO(data)) as archive:
        entries = archive.infolist()
        if not entries or sum(item.file_size for item in entries) > MAX_EXTRACTED:
            raise ValueError("Empty or oversized archive")
        prefix = f"deep-sea-runtime-{REVISION}"
        seen = set()
        for item in entries:
            parts = PurePosixPath(item.filename).parts
            if (not parts or parts[0] != prefix or
                any(p in (".", "..", ".git") or ":" in p or chr(92) in p for p in parts) or
                stat.S_ISLNK(item.external_attr >> 16)):
                raise ValueError(f"Unexpected archive member: {item.filename}")
            relative = parts[1:]
            if not relative:
                continue
            key = "/".join(relative).casefold()
            if key in seen:
                raise ValueError(f"Duplicate archive member: {item.filename}")
            seen.add(key)
            output = target.joinpath(*relative)
            if item.is_dir():
                output.mkdir(parents=True, exist_ok=True)
            else:
                output.parent.mkdir(parents=True, exist_ok=True)
                with archive.open(item) as source, output.open("xb") as dest:
                    shutil.copyfileobj(source, dest)
    for required in ("LICENSE", "README.md", "DeepSea.sln"):
        if not (target / required).is_file():
            raise ValueError(f"Missing upstream file: {required}")

def main() -> None:
    if DEST.exists():
        raise SystemExit(f"Destination already exists: {DEST}. Refusing to overwrite.")
    request = urllib.request.Request(URL, headers={"User-Agent": "OpenBioShock-source-import"})
    with urllib.request.urlopen(request, timeout=60) as response:
        data = response.read(MAX_DOWNLOAD + 1)
    if len(data) > MAX_DOWNLOAD:
        raise SystemExit("Archive exceeds download limit")
    DEST.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=DEST.parent) as temp:
        staging = Path(temp) / "snapshot"
        staging.mkdir()
        extract_snapshot(data, staging)
        staging.rename(DEST)
    print(f"Imported {REVISION} into {DEST}")
    print("Review all files, notices and dependencies before committing. No commit was created.")

if __name__ == "__main__":
    main()
