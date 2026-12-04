# Chromapick

Chromapick is a Chrome Manifest V3 browser extension for working with colors directly from the browser. It is built with .NET 9, Blazor WebAssembly, C#, and TypeScript.

<<<<<<< HEAD
The extension runs locally inside Chrome as an unpacked extension. It does not require a backend server or database.

## Features
=======
## Build and release
Run `npm install` once, then `npm run build` to publish the Blazor WebAssembly app, compile the TypeScript bridge, and create `dist-extension/`. In Chrome, open `chrome://extensions`, enable Developer mode, choose **Load unpacked**, and select `dist-extension/`.
>>>>>>> d4fb9f4be1e9c48dfe6f0ce823413141dcd3a0bb

- Pick a color from the screen with the browser EyeDropper API
- Convert colors between HEX, HEX8, RGB, RGBA, HSL, and HSLA
- Save color history locally and mark colors as favorites
- Generate complementary, analogous, triadic, split-complementary, and monochromatic palettes
- Lock palette colors while regenerating unlocked colors
- Export palettes as CSS variables or JSON
- Check WCAG contrast ratios for normal text, large text, and UI components
- Generate linear CSS gradients with direction controls
- Export gradients as CSS or JSON
- Inspect commonly used colors on the active webpage
- Copy color values and generated developer formats to the clipboard
- Use localStorage fallback when Chrome storage is unavailable

## Technology stack

| Area | Technology |
|---|---|
| Extension platform | Google Chrome Manifest V3 |
| Frontend | .NET 9 Blazor WebAssembly |
| Core logic | C# class library |
| Browser integration | TypeScript and JavaScript interop |
| Browser storage | `chrome.storage.local` |
| Testing | xUnit and .NET test SDK |
| Build tooling | npm, TypeScript compiler, and `dotnet publish` |

## Requirements

Install the following tools before running the project:

- .NET SDK 9.0 or later
- Node.js 20 or later
- npm
- Google Chrome or another Chromium browser with Manifest V3 support

Check the installed versions:

```powershell
dotnet --version
node --version
npm --version
```

## Project structure

```text
src/
  Chromapick.Core/             C# color models, converters, palettes, contrast, gradients
  Chromapick.Web/              Blazor WebAssembly UI and browser services
  Chromapick.Extension/        Manifest, TypeScript bridge, service worker, packaging

tests/Chromapick.Tests/        xUnit tests for the core library
docs/                          Roadmap, assessments, and workflow documentation
dist-extension/                Generated unpacked Chrome extension
```

See [docs/WORKFLOW.md](docs/WORKFLOW.md) for the complete architecture, runtime flow, build flow, and Mermaid diagrams.

## Install dependencies

From the repository root:

```powershell
npm install
```

The .NET dependencies are restored automatically by the .NET commands.

## Run tests

Run the complete .NET test suite:

```powershell
npm test
```

The tests cover color parsing, color conversion, palettes, history, contrast calculations, and gradient generation.

## Build the extension locally

Run the complete production build:

```powershell
npm run build
```

This performs the following steps:

1. Publishes the Blazor WebAssembly application.
2. Compiles the TypeScript bridge and service worker.
3. Packages the published UI, compiled scripts, manifest, icons, and framework files into `dist-extension/`.

Individual build commands are also available:

```powershell
npm run build:dotnet
npm run build:ts
npm run package
```

## Load the extension in Chrome

1. Run `npm run build`.
2. Open `chrome://extensions` in Chrome.
3. Enable **Developer mode**.
4. Click **Load unpacked**.
5. Select this folder:

```text
E:\code5thSem\portfolioProjects\chromapicker\dist-extension
```

6. Click the Chromapick extension icon to open the popup.

After changing source files, run `npm run build` again and click **Reload** on the Chromapick card in `chrome://extensions`.

Do not select `src/`, `src/Chromapick.Extension/`, or the repository root. Chrome must load the generated folder containing `manifest.json` directly.

## Manual verification checklist

- Open the Picker tab and sample a color.
- Open Converter and enter HEX, RGB, or HSL values.
- Copy each supported color format.
- Generate palettes and lock one or more swatches.
- Copy palette CSS and JSON exports.
- Test foreground and background contrast values.
- Generate a gradient and copy its CSS and JSON output.
- Open a normal webpage and use the Inspect tab.
- Select an inspected color and confirm it opens in the converter.
- Save, favorite, delete, and reload history entries.

## Important browser limitations

- The EyeDropper API requires a compatible Chromium browser.
- Webpage inspection may not work on `chrome://` pages, the Chrome Web Store, PDF viewers, or other restricted pages.
- The popup must be rebuilt and reloaded after source changes.
- The extension is currently intended for local unpacked testing and is not automatically published to the Chrome Web Store.

## Troubleshooting

### Chrome reports a reserved `_framework` folder

Run a fresh build:

```powershell
Remove-Item -Recurse -Force .\dist-extension
npm run build
```

Then load `dist-extension` again. The packaging script converts the Blazor framework folder to a Chrome-safe `framework` folder.

### The popup does not start

1. Open `chrome://extensions`.
2. Click **Reload** on Chromapick.
3. Click **Errors** on the extension card.
4. Confirm that `manifest.json`, `index.html`, `framework/`, and `bridge.js` exist directly inside `dist-extension/`.
5. Re-run `npm run build` if any files are missing.

### Webpage inspection returns no colors

Use a normal webpage such as a public website. Chrome blocks script injection on restricted pages and extension pages.

## Development status

The project roadmap contains 12 completed phases covering setup, browser integration, color processing, palettes, contrast, gradients, webpage inspection, UI refinement, testing, and packaging.

See [docs/CHECKLIST.md](docs/CHECKLIST.md) for phase details.
