# Compact Mission Prompt: Chromapick

Build a production-grade Chrome Extension (Manifest V3) Color Picker ("Chromapick") using a .NET-centered architecture.

## Core Directives
1. **Tech Stack**:
   - .NET 9.0 (installed SDK: 9.0.315), C# 13, Blazor WebAssembly (`Chromapick.Web`).
   - Core library (`Chromapick.Core`): Pure color math, conversion, palettes, WCAG contrast, gradients, export, unit tested with xUnit (`Chromapick.Tests`).
   - Extension shell (`Chromapick.Extension`): Manifest V3, TypeScript, Service Worker, EyeDropper API interop, `chrome.storage.local`.
2. **Phase Gating**:
   - Strictly follow the 12-phase roadmap. Stop and wait for user review/approval after each phase. No premature jumps.
3. **Key Architectural Constraints**:
   - Chrome MV3 CSP forbids `'unsafe-eval'`. Blazor WASM runs via interpreted/AOT WebAssembly; MV3 allows `wasm-unsafe-eval` in extension pages.
   - Popup/Sidepanel loads Blazor static publish assets (`_framework/*`) locally via relative paths without requiring any local dev server.
   - Decouple pure C# logic (`Chromapick.Core`) completely from browser/DOM APIs.
   - TypeScript handles Chrome APIs (EyeDropper, storage, clipboard, content scripts) and communicates with Blazor via JSInterop.
4. **Target Features**:
   - Eyedropper (`EyeDropper` API + fallback), Color Converter (HEX/RGB/HSL/alpha), Local History & Favorites, Palette Generator (harmonies, locking), WCAG AA/AAA Contrast Checker, CSS Gradient Generator, Webpage DOM Color Extractor, Export (CSS/JSON), Settings.
