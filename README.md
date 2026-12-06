<div align="center">
  # The Closing Shift — Webport
<div align="center">

<img src="maxresdefault.jpg" width="600" alt="maxresdefault.jpg">

A Unity project of **The Closing Shift** (Chilla's Art, LLC), reconstructed from the Android build and
adapted to run in a browser as a WebGL build.

The project was exported from the original APK with AssetRipper, so the files under
`ExportedProject/Assets/` are the decompiled/extracted game content: scenes, prefabs, meshes, textures,
animation, audio, video, materials, shaders and the recovered `Assembly-CSharp` scripts. The original
Android game assemblies are kept in `AuxiliaryFiles/` for reference.

- **Unity version: 2020.3.30f1**

## Opening it

1. Install Unity **2020.3.30f1** (or another 2020.3.x LTS release) through Unity Hub, with the
   **WebGL Build Support** module.
2. In Unity Hub choose *Add project from disk* and select the **`ExportedProject`** folder — not the
   repository root. `Assets/`, `Packages/` and `ProjectSettings/` live inside it.
3. Open it and let Unity generate `Library/` and import the assets. The first import is slow: the
   project is ~6.5 GB, mostly textures.

Scenes in the build settings, in order:

| # | Scene |
|---|-------|
| 0 | `Assets/Scenes/TCS_MainMenu.unity` |
| 1 | `Assets/Scenes/TCS_MainScene.unity` |

## Building for WebGL

Use the editor menu: **Tools → Build WebGL and Open in Browser**
(`Assets/Editor/WebGLBuilder.cs`).

That command applies the browser-safe settings the port needs and then builds:

- Output goes to `ExportedProject/Builds/WebGL/`, and a summary is written to
  `ExportedProject/webgl-build-report.txt`.
- Graphics API is forced to **OpenGLES3 only** (the project uses Linear color space, which needs WebGL 2 —
  there is no WebGL 1 fallback).
- Compression is **Gzip** with decompression fallback enabled, the default `APPLICATION` template,
  WASM linker target, and data caching on.
- `-s ERROR_ON_UNDEFINED_SYMBOLS=0` is added to the Emscripten args so the Steam native library's
  functions can stay unresolved — they are never called on WebGL.
- `EMSDK`/`EM_CONFIG`/`EMSCRIPTEN*` environment variables are cleared for the build so Unity uses its own
  bundled Emscripten toolchain instead of a separately installed emsdk.

A full build takes several minutes and produces a few hundred MB of output. Serve `Builds/WebGL` over HTTP — any static server
works, because decompression fallback is enabled and the page does not need special
`Content-Encoding: gzip` headers. Opening `index.html` from `file://` will not work.

Other editor helpers in `Assets/Editor/` (shrinking textures, stubbing compute shaders, exporting and
fixing console issues) run from their own menu items or report scripts.

## What is intentionally not in the repository

- **`Library/`** — Unity's generated import cache (~2.9 GB). Per-machine and fully rebuildable; Unity
  recreates it on first open.
- **`Builds/`** — the generated WebGL output folder (~519 MB). Its `WebGL.data.unityweb` alone is
  ~532 MB, over GitHub's 100 MB per-file limit, so it is not tracked as loose files: the current player
  is stored zipped and split into parts in [`webgl-build/`](webgl-build/README.md) instead. After a
  rebuild, `python pack-webgl.py` refreshes that archive and its checksums in one step.

Both are listed in `.gitignore`, so the Unity project itself stays source only. Get the playable build
from `webgl-build/`, or rebuild it locally with the menu command above.
