namespace Chromapick.Core.Models;

public readonly record struct HslColor(double H, double S, double L, double A = 1.0)
{
    public double ClampedHue => (H % 360 + 360) % 360;
    public double ClampedSaturation => Math.Clamp(S, 0.0, 100.0);
    public double ClampedLightness => Math.Clamp(L, 0.0, 100.0);
    public double ClampedAlpha => Math.Clamp(A, 0.0, 1.0);

    public string ToHslString()
    {
        var h = Math.Round(ClampedHue, 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var s = Math.Round(ClampedSaturation, 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var l = Math.Round(ClampedLightness, 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return $"hsl({h}, {s}%, {l}%)";
    }

    public string ToHslaString()
    {
        var h = Math.Round(ClampedHue, 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var s = Math.Round(ClampedSaturation, 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var l = Math.Round(ClampedLightness, 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var a = Math.Round(ClampedAlpha, 2).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return $"hsla({h}, {s}%, {l}%, {a})";
    }
}
