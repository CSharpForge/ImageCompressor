# ImageCompressor

A small Windows desktop app (WinForms, .NET Framework 4.8) for batch-compressing images.

Add images (drag and drop files or whole folders, or browse), pick a quality, and it saves a
compressed `.jpg` copy of each one in an output folder. Your originals are never changed, and
existing files are never overwritten: if a name is taken, ` (2)`, ` (3)` and so on is added. If
the compressed copy would be larger than the original, the original is copied through unchanged
instead.

## Features

- Drag and drop images or folders (subfolders included), or use Add files / Add folder
- Supported input formats: `.jpg`, `.jpeg`, `.png`, `.gif`, `.tif`, `.tiff`, `.bmp` (any letter case)
- Quality slider from 1 (smallest files) to 100 (best quality), default 80
- Before and after preview of the selected image, with the size it would end up at, and a
  100% zoom to check for compression artefacts
- Results for every file: size before and after, percent saved, and a plain reason for any failure,
  plus a running total of space saved
- Runs in the background with real progress and a Cancel button (Esc)
- Photos are turned the right way up using their EXIF orientation; transparent areas become white
- Remembers your quality and output folder between runs
- Per-monitor high-DPI support, keyboard shortcuts (Ctrl+O to add files, Delete to remove,
  Alt + underlined letter for buttons) and screen reader names on the main controls

Note: the compressed copy doesn't keep the original's metadata (camera details, GPS location).
Animated GIFs and multi-page TIFFs are saved as their first frame or page.

## Building from source

Requirements:

- Windows
- Visual Studio 2019+ (or the MSBuild / Build Tools equivalent) with the
  ".NET desktop development" workload

Open `ImageCompression.sln` in Visual Studio and build, or from a Developer Command Prompt:

```
msbuild ImageCompression.sln /p:Configuration=Release /p:Platform="Any CPU"
```

The compiled app will be in `ImageCompression\bin\Release\`.

A build check runs on every pull request (`.github/workflows/build.yml`) and keeps the compiled
app as a downloadable artifact on the run's page.

## Releases

Prebuilt binaries are published on the [Releases](../../releases) page. A new release is
built and published automatically whenever a tag matching `v*.*.*` (e.g. `v1.0.0`) is
pushed, via the workflow in `.github/workflows/release.yml`.
