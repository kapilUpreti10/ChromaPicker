namespace Chromapick.Core.Interfaces;

public interface IStorageService
{
    Task<T?> GetItemAsync<T>(string key);
    Task<bool> SetItemAsync<T>(string key, T value);
    Task<bool> RemoveItemAsync(string key);
}
