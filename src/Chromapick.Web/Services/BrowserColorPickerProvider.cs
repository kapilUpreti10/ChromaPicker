using Chromapick.Core.Interfaces;
using Chromapick.Core.Models;
using Microsoft.JSInterop;

namespace Chromapick.Web.Services;

public sealed class BrowserColorPickerProvider : IColorPickerProvider
{
    private readonly IJSRuntime _js;

    public BrowserColorPickerProvider(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<bool> IsSupportedAsync()
    {
        try
        {
            return await _js.InvokeAsync<bool>("chromapickBridge.isEyeDropperSupported");
        }
        catch
        {
            return false;
        }
    }

    public async Task<ColorPickResult> PickColorAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _js.InvokeAsync<BridgePickResponseDto>("chromapickBridge.openEyeDropper", cancellationToken);
            if (response == null)
            {
                return ColorPickResult.FromError("Null response from eye dropper bridge.");
            }

            if (response.Canceled)
            {
                return ColorPickResult.FromCancel();
            }

            if (response.Success && !string.IsNullOrWhiteSpace(response.Hex))
            {
                return ColorPickResult.FromSuccess(response.Hex);
            }

            return ColorPickResult.FromError(response.ErrorMessage ?? "Unknown color picker error.");
        }
        catch (TaskCanceledException)
        {
            return ColorPickResult.FromCancel();
        }
        catch (Exception ex)
        {
            return ColorPickResult.FromError(ex.Message);
        }
    }

    private sealed class BridgePickResponseDto
    {
        public bool Success { get; set; }
        public string? Hex { get; set; }
        public bool Canceled { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
