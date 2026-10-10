namespace Chromapick.Core.Models;

public sealed record ColorPickResult
{
    public bool Success { get; init; }
    public string? Hex { get; init; }
    public bool Canceled { get; init; }
    public string? ErrorMessage { get; init; }

    public static ColorPickResult FromSuccess(string hex) =>
        new() { Success = true, Hex = hex, Canceled = false };

    public static ColorPickResult FromCancel() =>
        new() { Success = false, Canceled = true };

    public static ColorPickResult FromError(string message) =>
        new() { Success = false, ErrorMessage = message, Canceled = false };
}
