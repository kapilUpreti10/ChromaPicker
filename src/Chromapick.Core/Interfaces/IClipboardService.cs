namespace Chromapick.Core.Interfaces;

public interface IClipboardService
{
    Task<bool> CopyTextAsync(string text);
}
