#!/usr/bin/env python3
"""Pack the built WebGL player into sub-100 MB parts for the repository.

Zips ExportedProject/Builds/WebGL, replaces the split parts in webgl-build/ and regenerates
webgl-build/SHA256SUMS.txt. Run it after a rebuild, then commit the parts.

    python pack-webgl.py                 # pack with the defaults
    python pack-webgl.py --keep-zip      # also leave the single zip in the temp folder
    python pack-webgl.py --part-mb 90    # different part size (must stay under 100)
"""

import argparse
import hashlib
import os
import sys
import tempfile
import zipfile

REPO = os.path.dirname(os.path.abspath(__file__))
DEFAULT_SOURCE = os.path.join(REPO, "ExportedProject", "Builds", "WebGL")
DEFAULT_OUT = os.path.join(REPO, "webgl-build")
ARCHIVE = "TheClosingShift-WebGL.zip"
# GitHub hard-blocks any single file over 100 MiB; leave room for byte/MiB rounding.
MAX_PART_MIB = 100
DEFAULT_PART_MIB = 95


def collect(src):
    files = []
    for directory, _, names in os.walk(src):
        for name in names:
            files.append(os.path.join(directory, name))
    return sorted(files)


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--source", default=DEFAULT_SOURCE, help="built WebGL folder (default: %(default)s)")
    parser.add_argument("--out", default=DEFAULT_OUT, help="where the parts go (default: %(default)s)")
    parser.add_argument("--part-mb", type=int, default=DEFAULT_PART_MIB,
                        help="maximum size of one part in MiB (default: %(default)s)")
    parser.add_argument("--keep-zip", action="store_true", help="keep the unsplit zip in the temp folder")
    args = parser.parse_args()

    source = os.path.abspath(args.source)
    out = os.path.abspath(args.out)
    if not 1 <= args.part_mb < MAX_PART_MIB:
        sys.exit("--part-mb must be between 1 and %d (GitHub blocks files of 100 MiB and up)" % (MAX_PART_MIB - 1))
    if not os.path.isdir(source):
        sys.exit("no build found at %s\nbuild it first: Unity > Tools > Build WebGL and Open in Browser" % source)

    files = collect(source)
    if not files:
        sys.exit("nothing to pack: %s is empty" % source)
    os.makedirs(out, exist_ok=True)

    zip_path = os.path.join(tempfile.gettempdir(), ARCHIVE)
    print("packing %d files from %s" % (len(files), source))
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED, compresslevel=1) as archive:
        for path in files:
            archive.write(path, os.path.relpath(path, source))

    with zipfile.ZipFile(zip_path) as archive:
        broken = archive.testzip()
        if broken is not None:
            sys.exit("archive is corrupt at %s" % broken)
        entries = len(archive.namelist())

    total = os.path.getsize(zip_path)
    part_bytes = args.part_mb * 1024 * 1024
    print("zip: %s, %d files, %.1f MiB" % (os.path.basename(zip_path), entries, total / 2 ** 20))

    # Drop the old parts before writing, so a smaller build cannot leave stale pieces behind.
    for name in sorted(os.listdir(out)):
        if name.startswith(ARCHIVE + "."):
            os.remove(os.path.join(out, name))

    sums = []
    whole = hashlib.sha256()
    index = 0
    with open(zip_path, "rb") as archive:
        while True:
            chunk = archive.read(part_bytes)
            if not chunk:
                break
            index += 1
            name = "%s.%03d" % (ARCHIVE, index)
            with open(os.path.join(out, name), "wb") as part:
                part.write(chunk)
            whole.update(chunk)
            sums.append((name, len(chunk), hashlib.sha256(chunk).hexdigest()))
            print("  %s  %6.1f MiB" % (name, len(chunk) / 2 ** 20))

    if index == 0:
        sys.exit("the zip came out empty")

    with open(os.path.join(out, "SHA256SUMS.txt"), "w", encoding="utf-8", newline="\n") as sums_file:
        sums_file.write("".join("%s  %s\n" % (digest, name) for name, _, digest in sums))

    if not args.keep_zip:
        os.remove(zip_path)

    largest = max(size for _, size, _ in sums)
    print("\n%d parts, largest %.1f MiB, joined %d bytes" % (index, largest / 2 ** 20, total))
    print("joined SHA-256: %s" % whole.hexdigest())
    print("\nnext: git add webgl-build && git commit -m \"Update WebGL player\" && git push")


if __name__ == "__main__":
    main()
