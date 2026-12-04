# Chromapick

> Advanced Browser Color Picker Extension built with .NET (Blazor WebAssembly), C#, and TypeScript for Google Chrome (Manifest V3).

## Status: Phases 1–12 Completed
All roadmap phases are implemented, including color picking, conversion, palettes, contrast analysis, gradients, webpage inspection, testing, and extension packaging. See [docs/CHECKLIST.md](docs/CHECKLIST.md) and the complete [workflow and architecture guide](docs/WORKFLOW.md).

## Build and release
Run `npm install` once, then `npm run build` to publish the Blazor WebAssembly app, compile the TypeScript bridge, and create `dist-extension/`. In Chrome, open `chrome://extensions`, enable Developer mode, choose **Load unpacked**, and select `dist-extension/`.

## Prerequisites
- .NET 9.0 SDK (`9.0.315` or later)
- Node.js (`v20+` or `v24+`) and npm
- Google Chrome (Chromium-based browser supporting Manifest V3)
