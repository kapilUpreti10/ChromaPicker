using Chromapick.Core;
using Chromapick.Core.Enums;
using Chromapick.Core.Models;
using Xunit;

namespace Chromapick.Tests;

public class ContrastCheckerTests
{
    [Fact]
    public void BlackOnWhite_ReturnsMaxContrast()
    {
        var black = ColorConverter.FromRgb(0, 0, 0);
        var white = ColorConverter.FromRgb(255, 255, 255);

        var result = ContrastChecker.Evaluate(black, white);

        Assert.InRange(result.Ratio, 20.9, 21.1);
    }

    [Fact]
    public void WhiteOnWhite_Returns1To1()
    {
        var white = ColorConverter.FromRgb(255, 255, 255);

        var result = ContrastChecker.Evaluate(white, white);

        Assert.Equal(1.0, Math.Round(result.Ratio, 2));
    }

    [Fact]
    public void BlackOnWhite_PassesAllLevels()
    {
        var black = ColorConverter.FromRgb(0, 0, 0);
        var white = ColorConverter.FromRgb(255, 255, 255);

        var result = ContrastChecker.Evaluate(black, white);

        Assert.True(result.PassesAA_NormalText);
        Assert.True(result.PassesAAA_NormalText);
        Assert.True(result.PassesAA_LargeText);
        Assert.True(result.PassesAAA_LargeText);
        Assert.True(result.PassesAA_UiComponent);
    }

    [Fact]
    public void WhiteOnWhite_FailsAllLevels()
    {
        var white = ColorConverter.FromRgb(255, 255, 255);

        var result = ContrastChecker.Evaluate(white, white);

        Assert.False(result.PassesAA_NormalText);
        Assert.False(result.PassesAAA_NormalText);
        Assert.False(result.PassesAA_LargeText);
        Assert.False(result.PassesAA_UiComponent);
    }

    [Fact]
    public void GrayOnWhite_PassesAA_LargeOnly()
    {
        var gray = ColorConverter.FromRgb(119, 119, 119);
        var white = ColorConverter.FromRgb(255, 255, 255);

        var result = ContrastChecker.Evaluate(gray, white);

        Assert.InRange(result.Ratio, 4.4, 4.6);
        Assert.False(result.PassesAA_NormalText);
        Assert.True(result.PassesAA_LargeText);
        Assert.True(result.PassesAA_UiComponent);
    }

    [Fact]
    public void Ratio_AtExactly4_5_PassesAA_NormalText()
    {
        var result = new ContrastResult
        {
            Ratio = 4.5,
            NormalTextLevel = WcagLevel.AA,
            LargeTextLevel = WcagLevel.AAA,
            UiComponentLevel = WcagLevel.AA
        };

        Assert.True(result.PassesAA_NormalText);
        Assert.False(result.PassesAAA_NormalText);
    }

    [Fact]
    public void Ratio_AtExactly7_0_PassesAAA_NormalText()
    {
        var result = new ContrastResult
        {
            Ratio = 7.0,
            NormalTextLevel = WcagLevel.AAA,
            LargeTextLevel = WcagLevel.AAA,
            UiComponentLevel = WcagLevel.AA
        };

        Assert.True(result.PassesAAA_NormalText);
    }

    [Fact]
    public void RelativeLuminance_Black_Is0()
    {
        var lum = ContrastChecker.RelativeLuminance(new RgbColor(0, 0, 0));
        Assert.Equal(0.0, Math.Round(lum, 4));
    }

    [Fact]
    public void RelativeLuminance_White_Is1()
    {
        var lum = ContrastChecker.RelativeLuminance(new RgbColor(255, 255, 255));
        Assert.Equal(1.0, Math.Round(lum, 4));
    }

    [Fact]
    public void RelativeLuminance_Blue_HasLowValue()
    {
        var lum = ContrastChecker.RelativeLuminance(new RgbColor(0, 0, 255));
        Assert.InRange(lum, 0.07, 0.08);
    }

    [Fact]
    public void SuggestForeground_OnDarkBg_ReturnsWhite()
    {
        var darkBg = ColorConverter.FromRgb(30, 30, 30);
        var suggested = ContrastChecker.SuggestForeground(darkBg);

        Assert.Equal("#FFFFFF", suggested.Hex);
    }

    [Fact]
    public void SuggestForeground_OnLightBg_ReturnsBlack()
    {
        var lightBg = ColorConverter.FromRgb(240, 240, 240);
        var suggested = ContrastChecker.SuggestForeground(lightBg);

        Assert.Equal("#000000", suggested.Hex);
    }

    [Fact]
    public void RatioDisplay_FormatsCorrectly()
    {
        var black = ColorConverter.FromRgb(0, 0, 0);
        var white = ColorConverter.FromRgb(255, 255, 255);

        var result = ContrastChecker.Evaluate(black, white);

        Assert.Equal("21.00:1", result.RatioDisplay);
    }

    [Fact]
    public void Evaluate_WithColorValue_MatchesRgbOverload()
    {
        var fgRgb = new RgbColor(59, 130, 246);
        var bgRgb = new RgbColor(255, 255, 255);

        var fgColor = ColorConverter.FromRgb(fgRgb);
        var bgColor = ColorConverter.FromRgb(bgRgb);

        var resultRgb = ContrastChecker.Evaluate(fgRgb, bgRgb);
        var resultColor = ContrastChecker.Evaluate(fgColor, bgColor);

        Assert.Equal(resultRgb.Ratio, resultColor.Ratio);
        Assert.Equal(resultRgb.NormalTextLevel, resultColor.NormalTextLevel);
    }

    [Fact]
    public void ContrastRatio_IsSymmetric()
    {
        var red = new RgbColor(255, 0, 0);
        var blue = new RgbColor(0, 0, 255);

        double ratio1 = ContrastChecker.ContrastRatio(red, blue);
        double ratio2 = ContrastChecker.ContrastRatio(blue, red);

        Assert.Equal(ratio1, ratio2, 4);
    }
}
