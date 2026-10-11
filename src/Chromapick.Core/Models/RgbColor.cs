namespace Chromapick.Core.Models;

public readonly record struct RgbColor(byte R, byte G, byte B, double A = 1.0)
{
    public double ClampedAlpha => Math.Clamp(A, 0.0, 1.0);

    public string ToRgbString() => $"rgb({R}, {G}, {B})";

    public string ToRgbaString()
    {
        var alphaFormatted = Math.Round(ClampedAlpha, 2).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return $"rgba({R}, {G}, {B}, {alphaFormatted})";
    }
}
