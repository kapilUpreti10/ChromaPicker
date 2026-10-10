// Bridge between Blazor WebAssembly and Chrome Extension APIs

declare global {
  interface Window {
    EyeDropper?: {
      new (): {
        open(options?: { signal?: AbortSignal }): Promise<{ sRGBHex: string }>;
      };
    };
    chromapickBridge: {
      openEyeDropper: () => Promise<string | null>;
      copyToClipboard: (text: string) => Promise<boolean>;
      getStorageItem: (key: string) => Promise<any>;
      setStorageItem: (key: string, value: any) => Promise<boolean>;
    };
  }
}

export function initBridge(): void {
  window.chromapickBridge = {
    async openEyeDropper(): Promise<string | null> {
      if (!window.EyeDropper) {
        console.warn('[Chromapick] EyeDropper API is not supported in this browser context.');
        throw new Error('EyeDropper API not supported');
      }

      try {
        const eyeDropper = new window.EyeDropper();
        const result = await eyeDropper.open();
        return result.sRGBHex;
      } catch (error: any) {
        // User aborted the eyedropper with Escape key or click outside
        if (error.name === 'AbortError' || error.message?.includes('abort') || error.message?.includes('canceled')) {
          return null;
        }
        console.error('[Chromapick] EyeDropper error:', error);
        throw error;
      }
    },

    async copyToClipboard(text: string): Promise<boolean> {
      try {
        await navigator.clipboard.writeText(text);
        return true;
      } catch (err) {
        console.error('[Chromapick] Clipboard copy failed:', err);
        return false;
      }
    },

    async getStorageItem(key: string): Promise<any> {
      if (typeof chrome !== 'undefined' && chrome.storage?.local) {
        const data = await chrome.storage.local.get(key);
        return data[key] ?? null;
      }
      return localStorage.getItem(key);
    },

    async setStorageItem(key: string, value: any): Promise<boolean> {
      if (typeof chrome !== 'undefined' && chrome.storage?.local) {
        await chrome.storage.local.set({ [key]: value });
        return true;
      }
      localStorage.setItem(key, JSON.stringify(value));
      return true;
    }
  };

  console.log('[Chromapick] chromapickBridge initialized.');
}

// Auto-run initialization in extension popup
initBridge();
