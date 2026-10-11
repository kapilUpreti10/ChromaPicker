using Chromapick.Core.Enums;

namespace Chromapick.Core.Models;

public sealed record ColorValue
{
    public RgbColor Rgb { get; init; }
    public HslColor Hsl { get; init; }
    public string Hex { get; init; } = string.Empty;
    public string Hex8 { get; init; } = string.Empty;
    public double Alpha => Rgb.ClampedAlpha;

    public string Format(ColorFormat format) => format switch
    {
        ColorFormat.Hex => Hex,
        ColorFormat.Hex8 => Hex8,
        ColorFormat.Rgb => Rgb.ToRgbString(),
        ColorFormat.Rgba => Rgb.ToRgbaString(),
        ColorFormat.Hsl => Hsl.ToHslString(),
        ColorFormat.Hsla => Hsl.ToHslaString(),
        _ => Hex
    };
}
