using System.Globalization;
using System.Text.RegularExpressions;
using Chromapick.Core.Models;

namespace Chromapick.Core;

public static class ColorConverter
{
    private static readonly Regex HexRegex = new(@"^#?([0-9a-fA-F]{3}|[0-9a-fA-F]{4}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$", RegexOptions.Compiled);
    private static readonly Regex RgbRegex = new(@"^rgba?\s*\(\s*(\d{1,3})\s*,\s*(\d{1,3})\s*,\s*(\d{1,3})(?:\s*,\s*([0-1]?\.?\d+|\d+))?\s*\)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex HslRegex = new(@"^hsla?\s*\(\s*(\d{1,3}(?:\.\d+)?)\s*,\s*(\d{1,3}(?:\.\d+)?)\s*%\s*,\s*(\d{1,3}(?:\.\d+)?)\s*%(?:\s*,\s*([0-1]?\.?\d+|\d+))?\s*\)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool TryParse(string input, out ColorValue color)
    {
        color = default!;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var trimmed = input.Trim();

        // 1. HEX match
        if (HexRegex.IsMatch(trimmed))
        {
            if (TryParseHex(trimmed, out var rgb))
            {
                color = FromRgb(rgb);
                return true;
            }
        }

        // 2. RGB / RGBA match
        var rgbMatch = RgbRegex.Match(trimmed);
        if (rgbMatch.Success)
        {
            if (byte.TryParse(rgbMatch.Groups[1].Value, out var r) &&
                byte.TryParse(rgbMatch.Groups[2].Value, out var g) &&
                byte.TryParse(rgbMatch.Groups[3].Value, out var b))
            {
                double a = 1.0;
                if (rgbMatch.Groups[4].Success && !string.IsNullOrWhiteSpace(rgbMatch.Groups[4].Value))
                {
                    if (double.TryParse(rgbMatch.Groups[4].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedA))
                    {
                        a = parsedA;
                    }
                }
                color = FromRgb(new RgbColor(r, g, b, a));
                return true;
            }
        }

        // 3. HSL / HSLA match
        var hslMatch = HslRegex.Match(trimmed);
        if (hslMatch.Success)
        {
            if (double.TryParse(hslMatch.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var h) &&
                double.TryParse(hslMatch.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var s) &&
                double.TryParse(hslMatch.Groups[3].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var l))
            {
                double a = 1.0;
                if (hslMatch.Groups[4].Success && !string.IsNullOrWhiteSpace(hslMatch.Groups[4].Value))
                {
                    if (double.TryParse(hslMatch.Groups[4].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedA))
                    {
                        a = parsedA;
                    }
                }
                color = FromHsl(new HslColor(h, s, l, a));
                return true;
            }
        }

        return false;
    }

    public static ColorValue FromRgb(byte r, byte g, byte b, double a = 1.0) =>
        FromRgb(new RgbColor(r, g, b, a));

    public static ColorValue FromRgb(RgbColor rgb)
    {
        var hsl = RgbToHsl(rgb);
        var hex = ToHex(rgb.R, rgb.G, rgb.B);
        var hex8 = ToHex8(rgb.R, rgb.G, rgb.B, rgb.ClampedAlpha);

        return new ColorValue
        {
            Rgb = rgb,
            Hsl = hsl,
            Hex = hex,
            Hex8 = hex8
        };
    }

    public static ColorValue FromHsl(double h, double s, double l, double a = 1.0) =>
        FromHsl(new HslColor(h, s, l, a));

    public static ColorValue FromHsl(HslColor hsl)
    {
        var rgb = HslToRgb(hsl);
        var hex = ToHex(rgb.R, rgb.G, rgb.B);
        var hex8 = ToHex8(rgb.R, rgb.G, rgb.B, hsl.ClampedAlpha);

        return new ColorValue
        {
            Rgb = rgb,
            Hsl = hsl,
            Hex = hex,
            Hex8 = hex8
        };
    }

    public static bool TryParseHex(string input, out RgbColor rgb)
    {
        rgb = default;
        var clean = input.Trim().TrimStart('#');

        if (clean.Length == 3) // #RGB -> #RRGGBB
        {
            clean = $"{clean[0]}{clean[0]}{clean[1]}{clean[1]}{clean[2]}{clean[2]}";
        }
        else if (clean.Length == 4) // #RGBA -> #RRGGBBAA
        {
            clean = $"{clean[0]}{clean[0]}{clean[1]}{clean[1]}{clean[2]}{clean[2]}{clean[3]}{clean[3]}";
        }

        if (clean.Length == 6)
        {
            if (byte.TryParse(clean.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) &&
                byte.TryParse(clean.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) &&
                byte.TryParse(clean.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b))
            {
                rgb = new RgbColor(r, g, b, 1.0);
                return true;
            }
        }
        else if (clean.Length == 8)
        {
            if (byte.TryParse(clean.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) &&
                byte.TryParse(clean.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) &&
                byte.TryParse(clean.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b) &&
                byte.TryParse(clean.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var a))
            {
                rgb = new RgbColor(r, g, b, Math.Round(a / 255.0, 2));
                return true;
            }
        }

        return false;
    }

    public static HslColor RgbToHsl(RgbColor rgb)
    {
        double r = rgb.R / 255.0;
        double g = rgb.G / 255.0;
        double b = rgb.B / 255.0;

        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double delta = max - min;

        double h = 0.0;
        double s = 0.0;
        double l = (max + min) / 2.0;

        if (delta > 0.00001)
        {
            s = l > 0.5 ? delta / (2.0 - max - min) : delta / (max + min);

            if (Math.Abs(max - r) < 0.00001)
            {
                h = ((g - b) / delta) + (g < b ? 6.0 : 0.0);
            }
            else if (Math.Abs(max - g) < 0.00001)
            {
                h = ((b - r) / delta) + 2.0;
            }
            else
            {
                h = ((r - g) / delta) + 4.0;
            }

            h *= 60.0;
        }

        return new HslColor(Math.Round(h, 1), Math.Round(s * 100.0, 1), Math.Round(l * 100.0, 1), rgb.ClampedAlpha);
    }

    public static RgbColor HslToRgb(HslColor hsl)
    {
        double h = hsl.ClampedHue / 360.0;
        double s = hsl.ClampedSaturation / 100.0;
        double l = hsl.ClampedLightness / 100.0;

        if (Math.Abs(s) < 0.00001)
        {
            byte grey = (byte)Math.Clamp(Math.Round(l * 255.0), 0, 255);
            return new RgbColor(grey, grey, grey, hsl.ClampedAlpha);
        }

        double q = l < 0.5 ? l * (1.0 + s) : l + s - (l * s);
        double p = 2.0 * l - q;

        double r = HueToRgb(p, q, h + (1.0 / 3.0));
        double g = HueToRgb(p, q, h);
        double b = HueToRgb(p, q, h - (1.0 / 3.0));

        return new RgbColor(
            (byte)Math.Clamp(Math.Round(r * 255.0), 0, 255),
            (byte)Math.Clamp(Math.Round(g * 255.0), 0, 255),
            (byte)Math.Clamp(Math.Round(b * 255.0), 0, 255),
            hsl.ClampedAlpha
        );
    }

    private static double HueToRgb(double p, double q, double t)
    {
        if (t < 0.0) t += 1.0;
        if (t > 1.0) t -= 1.0;
        if (t < 1.0 / 6.0) return p + (q - p) * 6.0 * t;
        if (t < 1.0 / 2.0) return q;
        if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6.0;
        return p;
    }

    public static string ToHex(byte r, byte g, byte b) =>
        $"#{r:X2}{g:X2}{b:X2}";

    public static string ToHex8(byte r, byte g, byte b, double alpha)
    {
        byte aByte = (byte)Math.Clamp(Math.Round(alpha * 255.0), 0, 255);
        return $"#{r:X2}{g:X2}{b:X2}{aByte:X2}";
    }
}
