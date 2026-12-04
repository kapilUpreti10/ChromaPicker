namespace Chromapick.Core.Models;

public sealed record InspectedColor
{
    public string Hex { get; init; } = "#000000";
    public int Count { get; init; }
    public string Source { get; init; } = "";
}
