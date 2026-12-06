# Quick Image Converter (QIMC)

![Version](https://img.shields.io/badge/version-6.1.0-3B82F6?style=flat-square)
![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D6?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-8.0%20WinForms-512BD4?style=flat-square)
![Processing](https://img.shields.io/badge/processing-16--bit%20Q16-10B981?style=flat-square)
![License](https://img.shields.io/badge/license-MIT-blue?style=flat-square)

**Quick Image Converter (QIMC)** is a fast, modern Windows desktop photo editor, format converter, batch folder processor, and OCR studio built on **.NET 8** and **Magick.NET (Q16)**. Designed with a sleek Windows 11 **Fluent Dark Studio** interface, QIMC makes single-photo editing and high-speed bulk folder conversion effortless while preserving maximum image quality.

---

## What QIMC Does

### Broad Image Format Support
| Direction | Supported Formats |
| :--- | :--- |
| **Open & Edit** | JPEG (`.jpg`, `.jpeg`), PNG (`.png`), WebP (`.webp`), AVIF (`.avif`), JPEG XL (`.jxl`), HEIC/HEIF (`.heic`, `.heif`), TIFF (`.tif`, `.tiff`), GIF (`.gif`), BMP (`.bmp`), TGA (`.tga`), Windows Icon (`.ico`), SVG (`.svg`, rasterized at 300 DPI with transparency), PSD (`.psd`), PCX (`.pcx`), and **Camera RAW** (`.dng`, `.cr2`, `.cr3`, `.nef`, `.arw`, `.orf`, `.rw2`) |
| **Save & Export** | JPEG, PNG, WebP, AVIF, JPEG XL (JXL), TIFF, GIF, BMP, TGA, **Multi-Size Windows Icon** (`.ico` with 16/32/48/256 px frames), PBM, and PDF |

### Editing & Geometry
- **Multi-step Undo (`Ctrl+Z`) & Redo (`Ctrl+Y`)**, **Revert to Original**, and **Unsaved Changes** protection.
- **Interactive Crop**: Full-frame preview with rule-of-thirds guides and `Shift` lock for 1:1 square crops.
- **Modern Resize**: Live-linked **Width × Height** with **Lock Aspect Ratio**, **Pixels (`px`)** or **Percentage (`%`)** mode, one-click presets (`25%`, `50%`, `75%`, `1280 px`, `1920 px`, `3840 px`), before/after megapixel summary, and selectable resampling filters (*Lanczos*, *Catrom/Bicubic*, *Mitchell*, *Nearest Neighbor*).
- **Straighten / Fine Rotate**: `-45°` to `+45°` (`0.1°` precision) with live alignment grid, fill colour selection, and automatic corner cropping.
- **Quick Geometry & Cleanup**: Rotate 90°/180°/270°, Flip Horizontal/Vertical, Auto-Trim, De-Skew (for scanned pages), Add Border, and **Strip Metadata** (removes EXIF, GPS location, camera info, and IPTC/XMP).

### Colour & Photographic Adjustments
- **Levels, Contrast & White Balance (`Ctrl+L`)**: Live RGB histogram with per-channel Black Point, White Point, Gamma, Brightness, Contrast, Saturation, Hue, **Temperature**, and **Tint** sliders.
- **Background Removal & Colour Tools**: **Make Colour Transparent** (checkerboard preview, click-to-pick colour, fuzziness slider), **Colour Replacement** (with right-click eyedropper), Auto-Level, Auto-Gamma, Greyscale, Quantize, and **sRGB / CMYK** colour space conversion.
- **Restoration**: Enhance, Despeckle, Adaptive Sharpen, and Adaptive Blur.

### Creative Effects & Interactive Studio Tools
- **Vignette Studio**: Live-preview photographic vignette with presets (*Classic Portrait*, *Subtle Lens*, *Dramatic Spotlight*, *Soft White Glow*, *Retro Warm Frame*, *Crisp Oval Border*), Intensity, Midpoint, Feather, Roundness (rectangle → oval → circle), custom colour, and a **draggable focal point** rendered in native 16-bit precision.
- **Artistic Effects**: Sepia Tone, Cartoonify, Oil Paint, Charcoal, Emboss, Solarize, and Negate.
- **Interactive Brushes**:
  - **Paintbrush / Airbrush / Watercolor** with graphical brush & size selectors, right-click colour picker, and per-stroke `Ctrl+Z` undo.
  - **Blur Brush** with configurable radius, strength, and edge-preserving threshold.
  - **Pixelate / Mosaic Brush** with grid-aligned mosaic blocks (ideal for redacting faces, text, or license plates).
  - Resize any brush on the fly with `[` and `]` keys.
- **WYSIWYG Image Watermark & Text Captions**: Drag to position, drag corner handles (or press `[` / `]`) to resize proportionally, snap to position presets, and preview exact **Opacity (%)** directly over the photo before applying.
- **OCR (Optical Character Recognition)**: Extract editable text from images using the integrated **Tesseract** engine (configurable in Settings).

### Optimize & Export + Multi-Threaded Batch Folder Conversion
- **Optimize & Export (`Ctrl+Shift+S`)**: Compare **JPEG**, **WebP**, **AVIF**, **JPEG XL**, and **PNG** side-by-side with quality control, Strip Metadata toggle, visual preview, and real-time estimated output file size & percentage savings.
- **Convert Folder**: Parallel multi-core batch converter (with configurable **Batch Workers** in Settings) supporting:
  - **Source Folder** and optional separate **Target Folder** (defaults to saving alongside source images; preserves subfolder trees when **Include subfolders** is enabled).
  - **All Supported Images**, **Camera RAW**, **SVG**, and all standard/modern formats.
  - Optional **Batch Resize** (shrink-to-fit with fast libjpeg DCT shrink-on-load), **Text Captions**, filename suffixes, and **Strip Metadata**.

### Inspectors, Navigation & Large-Image Performance
- **Modern EXIF Metadata Inspector**: Thumbnail hero header, 4 photography metric cards (*Aperture*, *Shutter Speed*, *ISO*, *Focal Length*), human-readable decoded tags, live search, category filter pills, CSV export, and one-click **Open in Google Maps** when GPS coordinates are present.
- **Live Application Memory Usage Monitor (`View → Memory Usage...`)**: Real-time Working Set, Private Memory, Managed vs. Native split, active Q16 image & Undo/Redo RAM/disk status, and a one-click **Free Unused Memory** button.
- **Fast Workflow**: Drag & drop onto the launcher, **Copy / Paste from Clipboard (`Ctrl+C` / `Ctrl+V`)**, and **Previous / Next Image in Folder (`←` / `→`)** with background pre-loading.
- **Engineered for Large Photos**: Uses screen-sized display proxies, zero-allocation viewport zooming, tiled copy-on-write brush undo, and memory-budgeted Undo/Redo with transparent lossless `.miff` temp-file spilling so 24–60 MP images remain responsive.

---

## Why 16-Bit (Q16) Image Processing?

QIMC is built on **Magick.NET-Q16**, meaning all internal colour calculations use **16 bits per colour channel** (64 bits per RGBA pixel) instead of the standard 8 bits per channel found in basic image utilities.

| Aspect | 8-Bit Processing (Q8) | 16-Bit Processing (Q16 — QIMC) |
| :--- | :--- | :--- |
| **Tones per channel (R, G, B, A)** | 256 levels | **65,536 levels** |
| **Total representable RGB colours** | ~16.7 million | **~281 trillion** |
| **Smooth skies & gradients** | Prone to visible stepping/banding after adjustments | **Silky-smooth transitions** with virtually zero banding |
| **Multi-step editing** | Rounding errors accumulate quickly across edits | **Minimal cumulative quality loss** across chained operations |
| **RAW / 16-bit TIFF & PNG sources** | Immediately truncated to 8-bit on open | **Preserves full tonal dynamic range** during editing |

### Key Advantages for Users
1. **No Banding in Gradients & Vignettes**: Adjusting Levels, Gamma, White Balance, or applying a subtle Vignette over a blue sky or studio backdrop stays smooth instead of breaking into blocky colour bands.
2. **Cleaner Multi-Step Workflows**: When you chain edits (e.g., Straighten → White Balance → Levels → Sharpen → Vignette → Resize), 16-bit headroom prevents rounding errors from degrading shadow and highlight detail before final export.
3. **Full Precision for High-Bit-Depth Sources**: Camera RAW, 16-bit PNG, and 16-bit TIFF images retain their extra shadow/highlight latitude throughout editing rather than losing precision on load.
4. **Smart Memory Management**: Because 16-bit pixel buffers use roughly double the RAM of 8-bit buffers, QIMC includes a configurable **Max Memory** limit (`Settings`, default 25% of system RAM), automatic disk spilling for large Undo/Redo histories, and a live **Memory Usage** monitor.

---

## Keyboard Shortcuts

| Shortcut | Action |
| :--- | :--- |
| `Ctrl+O` | Open image |
| `Ctrl+V` / `Ctrl+C` | Paste image from clipboard / Copy image to clipboard |
| `←` / `→` | Open previous / next image in the current folder |
| `Ctrl+Z` / `Ctrl+Y` | Undo / Redo (also undoes last brush stroke in Paint/Blur/Pixelate mode) |
| `Ctrl+L` | Levels, Contrast & White Balance |
| `Ctrl+Shift+S` | Optimize & Export |
| `Ctrl+W` | Close image window |
| `Ctrl++` / `Ctrl+-` / `Ctrl+0` | Zoom In / Zoom Out / Reset Zoom (when Fit to Window is off) |
| `[` / `]` | Decrease / increase brush diameter or watermark size |
| `F1` | Open QIMC Help |

---

## Building & Packaging

### Prerequisites
- Windows 10 / 11 (x64)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer)

### Build from Source
```powershell
cd qimc
dotnet build -c Release
```

### Package as a Single Standalone Executable
QIMC includes ready-to-use Visual Studio / CLI publish profiles under `qimc/Properties/PublishProfiles/`:

- **Standalone single `.exe`** (no .NET 8 runtime required on target PC):
  ```powershell
  cd qimc
  dotnet publish -p:PublishProfile=SingleFile-SelfContained-x64
  ```
- **Smaller single `.exe`** (requires .NET 8 Desktop Runtime on target PC):
  ```powershell
  cd qimc
  dotnet publish -p:PublishProfile=SingleFile-FrameworkDependent-x64
  ```

### Optional OCR Setup
1. Open **Settings** → **OCR (Experimental)**.
2. Click **Download Training Data** and download `eng.traineddata` (or another language pack from `tesseract-ocr/tessdata`).
3. Save it in a folder on your PC, click **Select** to choose that folder, tick **Enable OCR**, and click **OK**.

---

## Acknowledgments

- Thank you to **Dirk Lemstra** ([github.com/dlemstra](https://github.com/dlemstra)) for his outstanding work on **Magick.NET**.
- Powered by **ImageMagick** and **Tesseract OCR**.

---

## Licensing

Quick Image Converter (QIMC) is licensed under the **MIT License** — see [LICENSE.txt](LICENSE.txt) for full terms.

```text
Copyright 2023-2026 Andrew Woodhouse

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
```

### Third-Party Components
QIMC uses the following open-source libraries, each subject to its own license:
- **Magick.NET** / **ImageMagick** — Apache License 2.0
- **Tesseract (.NET wrapper & OCR engine)** — Apache License 2.0
- **ByteSize** — MIT License
