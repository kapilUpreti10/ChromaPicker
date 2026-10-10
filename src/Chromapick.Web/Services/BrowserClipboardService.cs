using Chromapick.Core.Interfaces;
using Microsoft.JSInterop;

namespace Chromapick.Web.Services;

public sealed class BrowserClipboardService : IClipboardService
{
    private readonly IJSRuntime _js;

    public BrowserClipboardService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<bool> CopyTextAsync(string text)
    {
        try
        {
            return await _js.InvokeAsync<bool>("chromapickBridge.copyToClipboard", text);
        }
        catch
        {
            return false;
        }
    }
}
