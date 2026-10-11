using Chromapick.Core.Enums;
using Chromapick.Core.Models;

namespace Chromapick.Core;

public static class PaletteGenerator
{
    public static ColorPalette Generate(ColorValue baseColor, HarmonyType harmony, ColorPalette? existing = null)
    {
        var hsl = baseColor.Hsl;
        var generatedColors = harmony switch
        {
            HarmonyType.Complementary => GenerateComplementary(hsl),
            HarmonyType.Analogous => GenerateAnalogous(hsl),
            HarmonyType.Triadic => GenerateTriadic(hsl),
            HarmonyType.SplitComplementary => GenerateSplitComplementary(hsl),
            HarmonyType.Monochromatic => GenerateMonochromatic(hsl),
            _ => GenerateComplementary(hsl)
        };

        var palette = new ColorPalette
        {
            Name = $"{harmony} Palette"
        };

        for (int i = 0; i < generatedColors.Count; i++)
        {
            // If existing item at this index is locked, preserve it
            if (existing != null && i < existing.Colors.Count && existing.Colors[i].IsLocked)
            {
                palette.Colors.Add(existing.Colors[i]);
            }
            else
            {
                palette.Colors.Add(new PaletteItem(generatedColors[i], false));
            }
        }

        return palette;
    }

    private static List<ColorValue> GenerateComplementary(HslColor baseHsl)
    {
        // 2-color base, expanded to 4 with lightness variations for usable UI
        var c1 = ColorConverter.FromHsl(baseHsl);
        var compHue = (baseHsl.H + 180.0) % 360.0;
        var c2 = ColorConverter.FromHsl(compHue, baseHsl.S, baseHsl.L);
        var c3 = ColorConverter.FromHsl(baseHsl.H, baseHsl.S, Math.Clamp(baseHsl.L + 20.0, 10.0, 90.0));
        var c4 = ColorConverter.FromHsl(compHue, baseHsl.S, Math.Clamp(baseHsl.L - 20.0, 10.0, 90.0));

        return new List<ColorValue> { c1, c2, c3, c4 };
    }

    private static List<ColorValue> GenerateAnalogous(HslColor baseHsl)
    {
        var h1 = (baseHsl.H - 30.0 + 360.0) % 360.0;
        var h2 = baseHsl.H;
        var h3 = (baseHsl.H + 30.0) % 360.0;
        var h4 = (baseHsl.H + 60.0) % 360.0;

        return new List<ColorValue>
        {
            ColorConverter.FromHsl(h1, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h2, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h3, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h4, baseHsl.S, baseHsl.L)
        };
    }

    private static List<ColorValue> GenerateTriadic(HslColor baseHsl)
    {
        var h1 = baseHsl.H;
        var h2 = (baseHsl.H + 120.0) % 360.0;
        var h3 = (baseHsl.H + 240.0) % 360.0;

        return new List<ColorValue>
        {
            ColorConverter.FromHsl(h1, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h2, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h3, baseHsl.S, baseHsl.L)
        };
    }

    private static List<ColorValue> GenerateSplitComplementary(HslColor baseHsl)
    {
        var h1 = baseHsl.H;
        var h2 = (baseHsl.H + 150.0) % 360.0;
        var h3 = (baseHsl.H + 210.0) % 360.0;

        return new List<ColorValue>
        {
            ColorConverter.FromHsl(h1, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h2, baseHsl.S, baseHsl.L),
            ColorConverter.FromHsl(h3, baseHsl.S, baseHsl.L)
        };
    }

    private static List<ColorValue> GenerateMonochromatic(HslColor baseHsl)
    {
        var s = baseHsl.S;
        return new List<ColorValue>
        {
            ColorConverter.FromHsl(baseHsl.H, s, Math.Clamp(baseHsl.L - 30.0, 10.0, 95.0)),
            ColorConverter.FromHsl(baseHsl.H, s, Math.Clamp(baseHsl.L - 15.0, 10.0, 95.0)),
            ColorConverter.FromHsl(baseHsl.H, s, baseHsl.L),
            ColorConverter.FromHsl(baseHsl.H, s, Math.Clamp(baseHsl.L + 15.0, 10.0, 95.0)),
            ColorConverter.FromHsl(baseHsl.H, s, Math.Clamp(baseHsl.L + 30.0, 10.0, 95.0))
        };
    }
}
