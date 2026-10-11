using System.Text.Json;
using Chromapick.Core.Interfaces;
using Microsoft.JSInterop;

namespace Chromapick.Web.Services;

public sealed class BrowserStorageService : IStorageService
{
    private readonly IJSRuntime _js;

    public BrowserStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<T?> GetItemAsync<T>(string key)
    {
        try
        {
            var raw = await _js.InvokeAsync<object?>("chromapickBridge.getStorageItem", key);
            if (raw == null) return default;

            if (raw is JsonElement jsonElement)
            {
                return JsonSerializer.Deserialize<T>(jsonElement.GetRawText());
            }

            var serialized = JsonSerializer.Serialize(raw);
            return JsonSerializer.Deserialize<T>(serialized);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Storage Error] Failed to read {key}: {ex.Message}");
            return default;
        }
    }

    public async Task<bool> SetItemAsync<T>(string key, T value)
    {
        try
        {
            return await _js.InvokeAsync<bool>("chromapickBridge.setStorageItem", key, value);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Storage Error] Failed to set {key}: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RemoveItemAsync(string key)
    {
        try
        {
            return await _js.InvokeAsync<bool>("chromapickBridge.setStorageItem", key, (object?)null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Storage Error] Failed to remove {key}: {ex.Message}");
            return false;
        }
    }
}
