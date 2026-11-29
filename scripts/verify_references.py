#!/usr/bin/env python3
from __future__ import annotations
import hashlib
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
FINGERPRINTS = ROOT / "scripts" / "reference-fingerprints.json"
REQUIRED = ROOT / "scripts" / "required-references.txt"


def main() -> int:
    if len(sys.argv) != 2:
        print("usage: verify_references.py DIRECTORY", file=sys.stderr)
        return 2
    directory = Path(sys.argv[1]).expanduser().resolve()
    required = [line.strip() for line in REQUIRED.read_text().splitlines() if line.strip()]
    data = json.loads(FINGERPRINTS.read_text())
    sets = [(data["runtime_label"], data["files"])]
    for alternate in data.get("alternate_sets", []):
        sets.append((alternate["runtime_label"], alternate["files"]))
    for label, files in sets:
        if sorted(required) != sorted(files):
            raise RuntimeError("required-references.txt and reference-fingerprints.json disagree")
    for label, files in sets:
        if matches(directory, files):
            print(f"verified {len(required)} private references: {label}", file=sys.stderr)
            print(directory)
            return 0
    raise RuntimeError(
        "private reference set mismatch: " + str(directory) +
        " matches no pinned runtime (" + "; ".join(label for label, _ in sets) + ")")


def matches(directory, files) -> bool:
    for name, digest in files.items():
        path = directory / name
        if not path.is_file():
            return False
        if hashlib.sha256(path.read_bytes()).hexdigest() != digest:
            return False
    return True


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as exc:
        print(f"reference validation failed: {exc}", file=sys.stderr)
        raise SystemExit(1)
