// Chromapick Extension Bridge (Interop between Blazor WASM and Chrome APIs)

export interface BridgePickResponse {
  success: boolean;
  hex?: string;
  canceled: boolean;
  errorMessage?: string;
}

declare global {
  interface Window {
    EyeDropper?: {
      new (): {
        open(options?: { signal?: AbortSignal }): Promise<{ sRGBHex: string }>;
      };
    };
    chromapickBridge: {
      isEyeDropperSupported: () => Promise<boolean>;
      openEyeDropper: () => Promise<BridgePickResponse>;
      copyToClipboard: (text: string) => Promise<boolean>;
      getStorageItem: (key: string) => Promise<any>;
      setStorageItem: (key: string, value: any) => Promise<boolean>;
       getActiveTabUrl: () => Promise<string | null>;
       inspectPageColors: () => Promise<Array<{ hex: string; count: number; source: string }>>;

    };
  }
}

let activeAbortController: AbortController | null = null;

export function initBridge(): void {
  window.chromapickBridge = {
    async isEyeDropperSupported(): Promise<boolean> {
      return typeof window.EyeDropper === 'function';
    },

    async openEyeDropper(): Promise<BridgePickResponse> {
      if (!window.EyeDropper) {
        return {
          success: false,
          canceled: false,
          errorMessage: 'Native EyeDropper API is not supported in this browser version.'
        };
      }

      // If an existing picker session is in flight, abort it first to prevent duplicates
      if (activeAbortController) {
        activeAbortController.abort();
        activeAbortController = null;
      }

      activeAbortController = new AbortController();

      try {
        const eyeDropper = new window.EyeDropper();
        const result = await eyeDropper.open({ signal: activeAbortController.signal });
        return {
          success: true,
          hex: result.sRGBHex.toUpperCase(),
          canceled: false
        };
      } catch (error: any) {
        const isAbort =
          error?.name === 'AbortError' ||
          error?.message?.toLowerCase().includes('abort') ||
          error?.message?.toLowerCase().includes('cancel') ||
          error?.message?.toLowerCase().includes('closed');

        if (isAbort) {
          return {
            success: false,
            canceled: true
          };
        }

        return {
          success: false,
          canceled: false,
          errorMessage: error?.message || 'Failed to sample color from screen.'
        };
      } finally {
        activeAbortController = null;
      }
    },

    async copyToClipboard(text: string): Promise<boolean> {
      if (!text) return false;
      try {
        if (navigator.clipboard?.writeText) {
          await navigator.clipboard.writeText(text);
          return true;
        }
        // Fallback for restricted clipboard context
        const textarea = document.createElement('textarea');
        textarea.value = text;
        textarea.style.position = 'fixed';
        textarea.style.opacity = '0';
        document.body.appendChild(textarea);
        textarea.focus();
        textarea.select();
        const success = document.execCommand('copy');
        document.body.removeChild(textarea);
        return success;
      } catch (err) {
        console.error('[Chromapick] Clipboard copy error:', err);
        return false;
      }
    },

    async getStorageItem(key: string): Promise<any> {
      try {
        if (typeof chrome !== 'undefined' && chrome.storage?.local) {
          const result = await chrome.storage.local.get(key);
          return result[key] ?? null;
        }
        const item = localStorage.getItem(key);
        return item ? JSON.parse(item) : null;
      } catch (err) {
        console.error(`[Chromapick] Storage read failed for key ${key}:`, err);
        return null;
      }
    },

    async setStorageItem(key: string, value: any): Promise<boolean> {
      try {
        if (typeof chrome !== 'undefined' && chrome.storage?.local) {
          await chrome.storage.local.set({ [key]: value });
          return true;
        }
        localStorage.setItem(key, JSON.stringify(value));
        return true;
      } catch (err) {
        console.error(`[Chromapick] Storage write failed for key ${key}:`, err);
        return false;
      }
    },

    async inspectPageColors(): Promise<Array<{ hex: string; count: number; source: string }>> {
      if (typeof chrome === 'undefined' || !chrome.tabs?.query || !chrome.scripting?.executeScript) return [];
      const tabs = await chrome.tabs.query({ active: true, currentWindow: true });
      const tabId = tabs[0]?.id;
      if (!tabId) return [];
      const results = await chrome.scripting.executeScript({ target: { tabId }, func: () => {
        const counts = new Map<string, number>();
        for (const element of Array.from(document.querySelectorAll<HTMLElement>('*'))) {
          for (const value of [getComputedStyle(element).color, getComputedStyle(element).backgroundColor, getComputedStyle(element).borderColor]) {
            const match = value.match(/^rgba?\((\d+),\s*(\d+),\s*(\d+)/);
            if (!match || value.endsWith(', 0)')) continue;
            const hex = `#${[match[1], match[2], match[3]].map(part => Number(part).toString(16).padStart(2, '0')).join('').toUpperCase()}`;
            counts.set(hex, (counts.get(hex) ?? 0) + 1);
          }
        }
        return Array.from(counts.entries()).sort((a, b) => b[1] - a[1]).slice(0, 24).map(([hex, count]) => ({ hex, count, source: 'computed-style' }));
      } });
      return results[0]?.result ?? [];
    },

    async getActiveTabUrl(): Promise<string | null> {
      try {
        if (typeof chrome !== 'undefined' && chrome.tabs?.query) {
          const tabs = await chrome.tabs.query({ active: true, currentWindow: true });
          return tabs[0]?.url ?? null;
        }
        return window.location.href;
      } catch {
        return null;
      }
    }
  };

  // Keyboard shortcut support in popup context (e.g. Escape to abort)
  window.addEventListener('keydown', (e: KeyboardEvent) => {
    if (e.key === 'Escape' && activeAbortController) {
      activeAbortController.abort();
      activeAbortController = null;
    }
  });

  console.log('[Chromapick] chromapickBridge initialized.');
}

initBridge();
