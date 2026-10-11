using Chromapick.Core;
using Chromapick.Core.Enums;
using Chromapick.Core.Models;
using Chromapick.Core.Validation;
using Xunit;

namespace Chromapick.Tests;

public class ColorConverterTests
{
    [Theory]
    [InlineData("#FF0000", 255, 0, 0, 1.0)]
    [InlineData("#00FF00", 0, 255, 0, 1.0)]
    [InlineData("#0000FF", 0, 0, 255, 1.0)]
    [InlineData("#FFFFFF", 255, 255, 255, 1.0)]
    [InlineData("#000000", 0, 0, 0, 1.0)]
    [InlineData("#F00", 255, 0, 0, 1.0)]       // shorthand
    [InlineData("#0F0", 0, 255, 0, 1.0)]
    [InlineData("#00F", 0, 0, 255, 1.0)]
    public void TryParseHex_StandardAndShorthand_Succeeds(string hex, byte expectedR, byte expectedG, byte expectedB, double expectedA)
    {
        var success = ColorConverter.TryParseHex(hex, out var rgb);

        Assert.True(success);
        Assert.Equal(expectedR, rgb.R);
        Assert.Equal(expectedG, rgb.G);
        Assert.Equal(expectedB, rgb.B);
        Assert.Equal(expectedA, rgb.ClampedAlpha);
    }

    [Theory]
    [InlineData("#FF000080", 255, 0, 0, 0.5)]
    [InlineData("#F008", 255, 0, 0, 0.53)] // #FF000088 -> 136/255 ~= 0.53
    public void TryParseHex_WithAlpha_ParsesCorrectly(string hex, byte expectedR, byte expectedG, byte expectedB, double expectedApproxA)
    {
        var success = ColorConverter.TryParseHex(hex, out var rgb);

        Assert.True(success);
        Assert.Equal(expectedR, rgb.R);
        Assert.Equal(expectedG, rgb.G);
        Assert.Equal(expectedB, rgb.B);
        Assert.InRange(rgb.ClampedAlpha, expectedApproxA - 0.05, expectedApproxA + 0.05);
    }

    [Fact]
    public void RgbToHsl_KnownValues_ConvertAccurately()
    {
        // Pure Red
        var redHsl = ColorConverter.RgbToHsl(new RgbColor(255, 0, 0));
        Assert.Equal(0.0, redHsl.H);
        Assert.Equal(100.0, redHsl.S);
        Assert.Equal(50.0, redHsl.L);

        // Pure Green
        var greenHsl = ColorConverter.RgbToHsl(new RgbColor(0, 255, 0));
        Assert.Equal(120.0, greenHsl.H);
        Assert.Equal(100.0, greenHsl.S);
        Assert.Equal(50.0, greenHsl.L);

        // Pure Blue
        var blueHsl = ColorConverter.RgbToHsl(new RgbColor(0, 0, 255));
        Assert.Equal(240.0, blueHsl.H);
        Assert.Equal(100.0, blueHsl.S);
        Assert.Equal(50.0, blueHsl.L);
    }

    [Fact]
    public void HslToRgb_RoundTrip_MatchesOriginalRgb()
    {
        var original = new RgbColor(59, 130, 246); // Tailwind blue-500
        var hsl = ColorConverter.RgbToHsl(original);
        var roundTrip = ColorConverter.HslToRgb(hsl);

        // Allow max +/- 1 due to integer rounding
        Assert.InRange(roundTrip.R, original.R - 1, original.R + 1);
        Assert.InRange(roundTrip.G, original.G - 1, original.G + 1);
        Assert.InRange(roundTrip.B, original.B - 1, original.B + 1);
    }

    [Fact]
    public void TryParse_SupportsRgbAndHslStrings()
    {
        Assert.True(ColorConverter.TryParse("rgb(255, 128, 0)", out var c1));
        Assert.Equal("#FF8000", c1.Hex);

        Assert.True(ColorConverter.TryParse("hsl(0, 100%, 50%)", out var c2));
        Assert.Equal("#FF0000", c2.Hex);

        Assert.True(ColorConverter.TryParse("rgba(255, 0, 0, 0.5)", out var c3));
        Assert.Equal(0.5, c3.Alpha);
    }

    [Fact]
    public void ColorValidator_RejectsInvalidInput()
    {
        Assert.False(ColorValidator.IsValidHex("not-a-color"));
        Assert.False(ColorValidator.IsValidHex("#12"));
        Assert.False(ColorValidator.IsValidHex("#12345"));
        Assert.False(ColorValidator.IsValidRgb("rgb(999, 0, 0)"));
        Assert.False(ColorValidator.IsValidColorString(""));
        Assert.False(ColorValidator.IsValidColorString(null));
    }

    [Fact]
    public void ColorValue_Format_ProducesExpectedOutputs()
    {
        var color = ColorConverter.FromRgb(255, 0, 0, 1.0);
        Assert.Equal("#FF0000", color.Format(ColorFormat.Hex));
        Assert.Equal("#FF0000FF", color.Format(ColorFormat.Hex8));
        Assert.Equal("rgb(255, 0, 0)", color.Format(ColorFormat.Rgb));
        Assert.Equal("hsl(0, 100%, 50%)", color.Format(ColorFormat.Hsl));
    }
}
