namespace Chromapick.Core.Models;

public sealed record ColorHistoryItem
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Hex { get; init; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
