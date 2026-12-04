namespace Chromapick.Core.Models;

public sealed record GradientValue
{
    public ColorValue Start { get; init; } = default!;
    public ColorValue End { get; init; } = default!;
    public GradientDirection Direction { get; init; }
}

public enum GradientDirection
{
    Right,
    BottomRight,
    Bottom,
    Left,
    TopLeft,
    Top,
    TopRight
}
