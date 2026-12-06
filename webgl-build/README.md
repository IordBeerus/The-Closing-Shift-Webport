# The Closing Shift — WebGL player (packed)

The built browser player, stored here as one zip split into parts so it can live in Git. GitHub blocks
any file larger than 100 MiB, and the player's data file alone is 532 MB, so the zip is cut into parts of
95 MiB or less.

Contents of the archive: `index.html`, `TemplateData/` and `Build/` (`WebGL.data.unityweb`,
`WebGL.wasm.unityweb`, `WebGL.framework.js.unityweb`, `WebGL.loader.js`).

## Rejoining the parts

**7-Zip (Windows)** — right-click `TheClosingShift-WebGL.zip.001` → *7-Zip* → *Extract…* and point it at
an empty folder. 7-Zip recognises `.001` as the start of a split archive and reads the rest automatically.

**Any terminal** (Git Bash, macOS, Linux), in this folder:

```bash
cat TheClosingShift-WebGL.zip.00* > TheClosingShift-WebGL.zip
unzip TheClosingShift-WebGL.zip -d player
```

**Windows `cmd`**, in this folder:

```
copy /b TheClosingShift-WebGL.zip.001+TheClosingShift-WebGL.zip.002+TheClosingShift-WebGL.zip.003+TheClosingShift-WebGL.zip.004+TheClosingShift-WebGL.zip.005+TheClosingShift-WebGL.zip.006 TheClosingShift-WebGL.zip
```

`SHA256SUMS.txt` holds the SHA-256 of each part, so you can check them individually with
`sha256sum -c SHA256SUMS.txt`. The packing script prints the joined size and hash every time it runs.

## Running it

Serve the extracted folder over HTTP — for example `python -m http.server` from inside it — then open
`http://127.0.0.1:8000/`. Decompression fallback is enabled in the build, so a plain static server is
enough; opening `index.html` from `file://` will not work.

To rebuild the player from source instead, use **Tools → Build WebGL and Open in Browser** in the
Unity project (see the repository README).

## Refreshing this archive after a rebuild

From the repository root:

```bash
python pack-webgl.py
```

It zips `ExportedProject/Builds/WebGL`, replaces every part in this folder (stale parts are deleted
first) and regenerates `SHA256SUMS.txt`. Then commit and push the result:

```bash
git add webgl-build && git commit -m "Update WebGL player" && git push
```
