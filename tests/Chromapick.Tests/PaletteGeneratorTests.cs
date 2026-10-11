using Chromapick.Core;
using Chromapick.Core.Enums;
using Chromapick.Core.Models;
using Xunit;

namespace Chromapick.Tests;

public class PaletteGeneratorTests
{
    [Fact]
    public void Generate_Complementary_ReturnsOppositeHue()
    {
        var red = ColorConverter.FromRgb(255, 0, 0); // Hue = 0
        var palette = PaletteGenerator.Generate(red, HarmonyType.Complementary);

        Assert.Equal(4, palette.Colors.Count);
        // Base color is at index 0
        Assert.Equal("#FF0000", palette.Colors[0].Color.Hex);
        // Complementary color should be cyan (~180 hue)
        Assert.InRange(palette.Colors[1].Color.Hsl.H, 179.0, 181.0);
    }

    [Fact]
    public void Generate_Triadic_ReturnsThreeEquidistantHues()
    {
        var red = ColorConverter.FromRgb(255, 0, 0); // Hue = 0
        var palette = PaletteGenerator.Generate(red, HarmonyType.Triadic);

        Assert.Equal(3, palette.Colors.Count);
        Assert.InRange(palette.Colors[0].Color.Hsl.H, 0.0, 1.0);
        Assert.InRange(palette.Colors[1].Color.Hsl.H, 119.0, 121.0);
        Assert.InRange(palette.Colors[2].Color.Hsl.H, 239.0, 241.0);
    }

    [Fact]
    public void Generate_Monochromatic_KeepsSameHueVaryingLightness()
    {
        var blue = ColorConverter.FromRgb(0, 0, 255); // Hue = 240
        var palette = PaletteGenerator.Generate(blue, HarmonyType.Monochromatic);

        Assert.Equal(5, palette.Colors.Count);
        foreach (var item in palette.Colors)
        {
            Assert.InRange(item.Color.Hsl.H, 239.0, 241.0);
        }
    }

    [Fact]
    public void Generate_PreservesLockedColors()
    {
        var red = ColorConverter.FromRgb(255, 0, 0);
        var initial = PaletteGenerator.Generate(red, HarmonyType.Complementary);

        // Lock item 1
        initial.Colors[1].IsLocked = true;
        var lockedHex = initial.Colors[1].Color.Hex;

        // Change base color to green and regenerate
        var green = ColorConverter.FromRgb(0, 255, 0);
        var updated = PaletteGenerator.Generate(green, HarmonyType.Complementary, initial);

        Assert.True(updated.Colors[1].IsLocked);
        Assert.Equal(lockedHex, updated.Colors[1].Color.Hex);
    }

    [Fact]
    public void Export_CssAndJson_ProducesValidFormattedStrings()
    {
        var red = ColorConverter.FromRgb(255, 0, 0);
        var palette = PaletteGenerator.Generate(red, HarmonyType.Triadic);

        var css = palette.ToCssVariables();
        Assert.Contains(":root {", css);
        Assert.Contains("--color-1: #FF0000;", css);

        var json = palette.ToJson();
        Assert.Contains("\"name\": \"Triadic Palette\"", json);
        Assert.Contains("#FF0000", json);
    }
}
