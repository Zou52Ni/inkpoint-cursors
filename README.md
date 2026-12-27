# Inkpoint Cursors

English · [简体中文](README.zh-CN.md) · [Download the latest release](https://github.com/Zou52Ni/inkpoint-cursors/releases/latest)

A black Windows cursor theme with a thin white outline, a rounded arrow and a compact pointing hand. The pack covers **17 Windows roles**. The optional **Chrome and Edge extension** covers **11 web cursor styles**, including the magnifying glass over photos and the divider between columns.

![Inkpoint on light and dark backgrounds. The bottom row shows the web cursors at 48 pixels.](docs/preview.png)

## Try it first

Extract the Windows ZIP and open `Preview.html` in Chrome or Edge. Move the pointer over a tile, switch between **Inkpoint** and **Browser**, and try the dark background. The preview runs locally and changes only the pointers inside the tiles. Keep the `extension` folder beside the HTML file.

## Windows

1. Get the **Windows ZIP** from [Releases](https://github.com/Zou52Ni/inkpoint-cursors/releases/latest) and extract the entire archive.
2. Review and run `Install.cmd` to select **Inkpoint** for your Windows account. The script validates the files and saves your previous pointer settings before it switches. It needs no administrator access and starts no background service.
3. Use `Restore.cmd` to return to the saved settings. Inkpoint stays available under **Mouse Properties → Pointers**. The Chinese entry points are `Install.zh-CN.cmd` and `Restore.zh-CN.cmd`.

The installer writes the native files and `previous.json` to `%LOCALAPPDATA%\Microsoft\Windows\Cursors\Inkpoint`. Installing again while Inkpoint is active preserves the backup. Switching in from another scheme saves that scheme as the new restore point. Keep the files for your original scheme in place.

If another scheme named **Inkpoint** points outside the installation folder, setup stops before replacing the scheme. Preserve that scheme under a different name and free the name **Inkpoint** before retrying. Restore rejects incomplete backup entries before changing any pointer settings. If that happens, use **Mouse Properties → Pointers** to select the previous scheme manually.

If Windows blocks an unsigned script, use **Mouse Properties → Pointers → Browse** to select files from `cursors` manually and save the scheme under a new name. If Person Select reverts after a system refresh, running the installer again refreshes that role.

## Optional web cursors

[Windows pointer settings](https://learn.microsoft.com/en-us/windows/win32/menurc/about-cursors) cover standard roles. [Chromium provides its own artwork](https://chromium.googlesource.com/chromium/src/+/main/ui/base/win/win_cursor_factory.cc) for several other shapes. The extension replaces matching CSS cursor keywords on a page you choose.

1. Extract the **Browser ZIP** to a folder you plan to keep, or use the Windows package's `extension` directory.
2. In [Edge](https://learn.microsoft.com/en-us/microsoft-edge/extensions/getting-started/extension-sideloading) or [Chrome](https://developer.chrome.com/docs/extensions/get-started/tutorial/hello-world#load-unpacked), open the extensions manager, enable Developer mode and choose **Load unpacked**. Select the folder containing `manifest.json`.
3. On a regular website, click **Inkpoint Cursors** in the extensions menu. **ON** means the current page is enabled. Move the mouse over the target. Click again to restore the page's cursors. Reloading the page also ends the session.

| Task | CSS cursor keywords |
| --- | --- |
| Move a divider | `col-resize`, `row-resize` |
| Inspect a picture | `zoom-in`, `zoom-out` |
| Pan or drag | `grab`, `grabbing` |
| Select or edit | `cell`, `vertical-text` |
| Copy, link or open a menu | `copy`, `alias`, `context-menu` |

The extension uses `activeTab` and `scripting` to check the computed cursor under the pointer in the main document. It has no persistent site access and sends no data over the network. A **!** badge means the page blocked the extension. Browser controls, restricted pages, embedded frames and desktop apps are outside its reach. Custom cursor URLs and canvas-drawn pointers stay intact. Page policies and high-priority CSS may prevent an override.

The `extras` folder also includes the 11 styles as individual CUR files for apps with custom cursor support. Assigning them to a Windows role would change that role everywhere it is used.

## Build and check

The prebuilt files are ready to use. To regenerate them on 64-bit Windows with .NET Framework 4.8 and WPF, run the following in PowerShell from the repository root. The Python checks use only the standard library. The installer test checks backup entries and scheme paths in memory without changing Windows settings.

```powershell
.\build.ps1
python tests/check.py
.\tests\installer.ps1
```

The generator in [src](src) draws each size independently at triple resolution, then downsamples with alpha-aware filtering. Static cursors include 32, 40, 48, 56, 64, 72, 80, 96, 112 and 128 px. The working and busy animations run for 24 frames per loop in six sizes up to 96 px. Open `tests/web.html` locally in Chrome or Edge for the browser smoke test. Building and testing leave the selected Windows scheme alone.

[Report a problem](https://github.com/Zou52Ni/inkpoint-cursors/issues) with the cursor name, Windows scale, browser or app version and a short example. Crop private details out of screenshots.

Inkpoint is an independent project. Its visual references include the round pointer seen in OpenAI computer-use demos and the compact hand in Jepri Creations' Windows 11 Cursors Light HD v2. The included artwork is drawn from this repository's own paths.
