# Phase 1: Environment Assessment, Feasibility, and Risk Register

## 1. Environment Assessment
- **Operating System**: Windows (win32, x64)
- **.NET SDK**: `9.0.315` (SDKs installed: `9.0.300`, `9.0.315`). Target Framework: `net9.0`. *(Note: .NET 10 is preview/future; .NET 9.0 is the active LTS/current runtime installed and supported)*
- **Node.js**: `v24.3.0`
- **npm**: `11.19.0`
- **Source Control**: Git repository initialized with `.gitignore`.

---

## 2. Technical Feasibility: Blazor WebAssembly in Chrome Manifest V3

### 2.1 Content Security Policy (CSP)
- **Constraint**: Chrome Extension Manifest V3 enforces strict CSP for extension pages:
  `script-src 'self' 'wasm-unsafe-eval'; object-src 'self';`
- **Feasibility**: Blazor WebAssembly runtime (`dotnet.native.wasm` and `dotnet.js`) executes WebAssembly. Under MV3, the keyword `'wasm-unsafe-eval'` is permitted in `extension_pages` CSP, allowing compiled WebAssembly module instantiation (`WebAssembly.instantiateStreaming` / `WebAssembly.instantiate`).
- **Required `manifest.json` declaration**:
  ```json
  "content_security_policy": {
    "extension_pages": "script-src 'self' 'wasm-unsafe-eval'; object-src 'self';"
  }
  ```

### 2.2 Relative Asset Loading & Base Path
- **Constraint**: Chrome extension pages run under `chrome-extension://<id>/`.
- **Mitigation**: Configure `<base href="./" />` instead of `<base href="/" />` in `index.html`. This ensures `_framework/*`, CSS, and JSInterop assets resolve relative to the extension folder rather than origin root.

### 2.3 Standalone Offline Execution
- **Constraint**: The extension must run without a local development server or ASP.NET Core backend.
- **Mitigation**: Blazor WebAssembly will be published using `dotnet publish -c Release -p:PublishTrimmed=true`, placing static publish assets directly into the extension distribution folder.

### 2.4 Cold Start & Popup Lifecycle
- **Constraint**: Chrome extension popups tear down immediately when focus is lost. Blazor WebAssembly has an initial startup latency (~200ms - 500ms for runtime initialization).
- **Mitigation**:
  1. Optimize bundle size via assembly trimming and disable unneeded globalization invariants (`InvariantGlobalization=true`).
  2. Implement local state sync with `chrome.storage.local` to restore state instantly upon popup opening.
  3. Offer a dedicated tab/window or side-panel option for prolonged workflow sessions.

---

## 3. Technical Risk Register

| Risk ID | Description | Impact | Likelihood | Mitigation Strategy |
|---|---|---|---|---|
| **R-01** | MV3 CSP rejects WebAssembly execution | High | Low | Explicitly declare `'wasm-unsafe-eval'` in `manifest.json` under `extension_pages.content_security_policy`. |
| **R-02** | Asset path resolution failure (`_framework` 404) | High | Medium | Use relative `<base href="./" />` and verify publish output mapping during packaging. |
| **R-03** | Startup latency in short-lived popup | Medium | Medium | Enable trimming, invariant globalization, lightweight component tree, and instant cached rendering. |
| **R-04** | Restricted pages for Eyedropper API | High | Medium | Check active tab URL (`chrome://`, `chrome-extension://`, WebStore); provide clear user warnings and safe fallbacks. |
| **R-05** | Loss of state when popup closes | Medium | High | Persist history, active selections, and settings to `chrome.storage.local` on every state change. |

---

## 4. Proposed Solution Architecture & Directory Structure

```
Chromapick/
├── Chromapick.sln
├── docs/
│   ├── COMPACT_PROMPT.md
│   ├── PHASE_1_ASSESSMENT.md
│   └── CHECKLIST.md
├── src/
│   ├── Chromapick.Core/             # Pure C# color logic, math, models, contrast, palettes
│   ├── Chromapick.Web/              # Blazor WebAssembly UI components and bridge interop
│   └── Chromapick.Extension/        # TypeScript, Manifest V3, background SW, content scripts
├── tests/
│   └── Chromapick.Tests/            # xUnit automated tests for Chromapick.Core
├── package.json                     # Root orchestrator scripts (npm run build, test, package)
└── README.md
```
