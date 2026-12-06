# The Closing Shift — WebGL player (packed)

The built browser player, stored here as one zip split into six parts so it can live in Git. GitHub
blocks any file larger than 100 MiB, and the player's data file alone is 532 MB, so the zip is cut into
parts of 95 MiB or less.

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

The rejoined file must be exactly **572,528,769 bytes** with SHA-256
`0ad9a9f07aab8bd1c2aa6cef0d00de3132b54c70d0a81195adcea632510d7088`. `SHA256SUMS.txt` holds the hash of
each part if you want to check the downloads individually (`sha256sum -c SHA256SUMS.txt`).

## Running it

Serve the extracted folder over HTTP — for example `python -m http.server` from inside it — then open
`http://127.0.0.1:8000/`. Decompression fallback is enabled in the build, so a plain static server is
enough; opening `index.html` from `file://` will not work.

To rebuild the player from source instead, use **Tools → Build WebGL and Open in Browser** in the
Unity project (see the repository README).
