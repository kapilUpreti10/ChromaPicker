# Chromapick

> Advanced Browser Color Picker Extension built with .NET (Blazor WebAssembly), C#, and TypeScript for Google Chrome (Manifest V3).

## Build and release
Run `npm install` once, then `npm run build` to publish the Blazor WebAssembly app, compile the TypeScript bridge, and create `dist-extension/`. In Chrome, open `chrome://extensions`, enable Developer mode, choose **Load unpacked**, and select `dist-extension/`.

## Prerequisites
- .NET 9.0 SDK (`9.0.315` or later)
- Node.js (`v20+` or `v24+`) and npm
- Google Chrome (Chromium-based browser supporting Manifest V3)
