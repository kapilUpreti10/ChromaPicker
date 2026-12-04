// Node.js Packaging script to bundle Blazor WebAssembly static assets + Extension scripts into dist-extension/
const fs = require('fs');
const path = require('path');

const ROOT_DIR = path.resolve(__dirname, '../../..');
const BLAZOR_PUBLISH_DIR = path.join(ROOT_DIR, 'src/Chromapick.Web/bin/Release/net9.0/publish/wwwroot');
const EXT_SRC_DIR = path.join(ROOT_DIR, 'src/Chromapick.Extension');
const DIST_DIR = path.join(ROOT_DIR, 'dist-extension');

function copyDirRecursive(src, dest) {
  if (!fs.existsSync(dest)) {
    fs.mkdirSync(dest, { recursive: true });
  }

  const entries = fs.readdirSync(src, { withFileTypes: true });
  for (const entry of entries) {
    const srcPath = path.join(src, entry.name);
    const destPath = path.join(dest, entry.name);

    if (entry.isDirectory()) {
      copyDirRecursive(srcPath, destPath);
    } else {
      fs.copyFileSync(srcPath, destPath);
    }
  }
}

function createDummyPng(filePath, size) {
  // Minimal valid 1x1 base64 PNG buffer
  const base64Png = 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==';
  fs.writeFileSync(filePath, Buffer.from(base64Png, 'base64'));
}

async function bundle() {
  console.log('[Packaging] Creating dist-extension directory...');
  if (!fs.existsSync(DIST_DIR)) {
    fs.mkdirSync(DIST_DIR, { recursive: true });
  }

  // 1. Copy Blazor published wwwroot into dist-extension
  if (fs.existsSync(BLAZOR_PUBLISH_DIR)) {
    console.log('[Packaging] Copying Blazor publish assets from:', BLAZOR_PUBLISH_DIR);
    copyDirRecursive(BLAZOR_PUBLISH_DIR, DIST_DIR);
  } else {
    console.warn('[Packaging] Warning: Blazor publish directory does not exist yet. Run `npm run build:dotnet` first.');
  }

  // 2. Copy manifest.json
  const manifestSrc = path.join(EXT_SRC_DIR, 'manifest.json');
  if (fs.existsSync(manifestSrc)) {
    console.log('[Packaging] Copying manifest.json');
    fs.copyFileSync(manifestSrc, path.join(DIST_DIR, 'manifest.json'));
  }

  // 3. Ensure icons exist
  const iconsDir = path.join(DIST_DIR, 'icons');
  if (!fs.existsSync(iconsDir)) {
    fs.mkdirSync(iconsDir, { recursive: true });
  }
  for (const size of [16, 48, 128]) {
    const iconPath = path.join(iconsDir, `icon${size}.png`);
    if (!fs.existsSync(iconPath)) {
      createDummyPng(iconPath, size);
    }
  }

  // 4. Ensure bridge.js is copied to dist-extension root & included in index.html
  const compiledBridge = path.join(DIST_DIR, 'js/interop/bridge.js');
  const targetBridge = path.join(DIST_DIR, 'bridge.js');
  if (fs.existsSync(compiledBridge)) {
    fs.copyFileSync(compiledBridge, targetBridge);
  }

  // 5. Ensure background service worker is at root
  const compiledBg = path.join(DIST_DIR, 'js/background/service-worker.js');
  const targetBg = path.join(DIST_DIR, 'background.js');
  if (fs.existsSync(compiledBg)) {
    fs.copyFileSync(compiledBg, targetBg);
  }

  const frameworkDir = path.join(DIST_DIR, '_framework');
  const renamedFrameworkDir = path.join(DIST_DIR, 'framework');
  if (fs.existsSync(frameworkDir)) {
    if (fs.existsSync(renamedFrameworkDir)) {
      fs.rmSync(renamedFrameworkDir, { recursive: true, force: true });
    }
    fs.renameSync(frameworkDir, renamedFrameworkDir);
  }

  const loaderPath = path.join(DIST_DIR, 'blazor-start.js');
  fs.writeFileSync(loaderPath, "const startBlazor = () => Blazor.start({ loadBootResource: (type, name, defaultUri) => defaultUri.replace(/_framework\\//g, 'framework/') });\nif (window.chromapickBridge) { startBlazor(); } else { window.addEventListener('chromapick-bridge-ready', startBlazor, { once: true }); }\n", 'utf8');

  const indexHtmlPath = path.join(DIST_DIR, 'index.html');
  if (fs.existsSync(indexHtmlPath)) {
    let htmlContent = fs.readFileSync(indexHtmlPath, 'utf8');
    htmlContent = htmlContent.replaceAll('_framework/', 'framework/');
    htmlContent = htmlContent.replace(
      '<script src="framework/blazor.webassembly.js"></script>',
      '<script src="bridge.js"></script>\n    <script src="framework/blazor.webassembly.js" autostart="false"></script>\n    <script src="blazor-start.js"></script>'
    );
    fs.writeFileSync(indexHtmlPath, htmlContent, 'utf8');
    console.log('[Packaging] Prepared extension-safe Blazor framework paths');
  }

  console.log('[Packaging] Extension packaging completed successfully -> dist-extension/');
}

bundle().catch((err) => {
  console.error('[Packaging] Error:', err);
  process.exit(1);
});
