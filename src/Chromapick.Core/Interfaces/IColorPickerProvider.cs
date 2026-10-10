using Chromapick.Core.Models;

namespace Chromapick.Core.Interfaces;

public interface IColorPickerProvider
{
    Task<bool> IsSupportedAsync();
    Task<ColorPickResult> PickColorAsync(CancellationToken cancellationToken = default);
}
