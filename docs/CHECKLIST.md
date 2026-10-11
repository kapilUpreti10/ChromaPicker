# Chromapick Development Checklist & Phase Tracker

- [x] **Phase 1: Environment and repository inspection**
  - [x] Environment inspection (.NET SDK 9.0.315, Node v24.3.0, npm 11.19.0)
  - [x] Feasibility analysis of Blazor WASM + Manifest V3
  - [x] Risk register documented
  - [x] Directory structure planned
  - [x] Compact prompt formulated for downstream continuity

- [x] **Phase 2: Solution scaffold & working extension skeleton**
  - [x] Initialize `Chromapick.Core`, `Chromapick.Web` (Blazor WASM), `Chromapick.Tests`
  - [x] Initialize `Chromapick.Extension` (Manifest V3, TypeScript, bundler)
  - [x] Build and verify minimal popup running Blazor in Chrome (`dist-extension/`)

- [x] **Phase 3: Browser integration and native eyedropper**
  - [x] Implement `IColorPickerProvider`, `IClipboardService`, and `ColorPickResult` domain models
  - [x] Implement `BrowserColorPickerProvider` and `BrowserClipboardService` with JSInterop
  - [x] Native EyeDropper API integration in `bridge.ts` with signal abort, deduplication, and Esc key handling
  - [x] UI integration in `Home.razor` with live hex copy and status messages
  - [x] Unit tests for picker models and pipeline verification in `dist-extension/`
- [x] **Phase 4: C# color engine**
  - [x] Implement domain models: `RgbColor`, `HslColor`, `ColorValue`, and `ColorFormat`
  - [x] Implement `ColorConverter` for HEX (standard and shorthand), HEX8, RGB, RGBA, HSL, HSLA with alpha support
  - [x] Implement `ColorValidator` for format validation and boundary checks
  - [x] Write 19 comprehensive unit tests in `Chromapick.Tests` covering conversions, round-trips, and boundaries
  - [x] Verified full build and bundle generation in `dist-extension/`
- [x] **Phase 5: Converter interface and color history**
  - [x] Implement `ColorHistoryItem` and `IStorageService` in `Chromapick.Core`
  - [x] Implement `ColorHistoryManager` with duplicate prevention, recency promotion, favorite pinning, and size trimming
  - [x] Implement `BrowserStorageService` backing `chrome.storage.local` with fallback
  - [x] Build multi-tab popup UI in `Home.razor` (Picker, Converter with all format copy buttons, History grid with favorites/delete/clear)
  - [x] Unit tests for `ColorHistoryManager` (all 5 tests passing; total 24 tests passing)
  - [x] Verified full build and bundle in `dist-extension/`
- [ ] **Phase 6: Palette generation**
- [ ] **Phase 7: Contrast checker and accessibility utilities**
- [ ] **Phase 8: Gradient generator and developer exports**
- [ ] **Phase 9: Webpage color inspection**
- [ ] **Phase 10: UI/UX refinement**
- [ ] **Phase 11: Comprehensive testing and hardening**
- [ ] **Phase 12: Release and distribution**
