using Chromapick.Core.Enums;
using Chromapick.Core.Models;

namespace Chromapick.Core;

public static class ContrastChecker
{
    public static double RelativeLuminance(RgbColor color)
    {
        double rs = color.R / 255.0;
        double gs = color.G / 255.0;
        double bs = color.B / 255.0;

        double r = rs <= 0.03928 ? rs / 12.92 : Math.Pow((rs + 0.055) / 1.055, 2.4);
        double g = gs <= 0.03928 ? gs / 12.92 : Math.Pow((gs + 0.055) / 1.055, 2.4);
        double b = bs <= 0.03928 ? bs / 12.92 : Math.Pow((bs + 0.055) / 1.055, 2.4);

        return 0.2126 * r + 0.7152 * g + 0.0722 * b;
    }

    public static double ContrastRatio(RgbColor foreground, RgbColor background)
    {
        double lum1 = RelativeLuminance(foreground);
        double lum2 = RelativeLuminance(background);

        double lighter = Math.Max(lum1, lum2);
        double darker = Math.Min(lum1, lum2);

        return (lighter + 0.05) / (darker + 0.05);
    }

    public static double ContrastRatio(ColorValue foreground, ColorValue background) =>
        ContrastRatio(foreground.Rgb, background.Rgb);

    public static ContrastResult Evaluate(RgbColor foreground, RgbColor background)
    {
        double ratio = ContrastRatio(foreground, background);
        return BuildResult(ratio);
    }

    public static ContrastResult Evaluate(ColorValue foreground, ColorValue background)
    {
        double ratio = ContrastRatio(foreground, background);
        return BuildResult(ratio);
    }

    public static ColorValue SuggestForeground(ColorValue background)
    {
        var white = ColorConverter.FromRgb(255, 255, 255);
        var black = ColorConverter.FromRgb(0, 0, 0);

        double whiteRatio = ContrastRatio(white, background);
        double blackRatio = ContrastRatio(black, background);

        return whiteRatio >= blackRatio ? white : black;
    }

    private static ContrastResult BuildResult(double ratio)
    {
        return new ContrastResult
        {
            Ratio = ratio,
            NormalTextLevel = ratio >= 7.0 ? WcagLevel.AAA
                            : ratio >= 4.5 ? WcagLevel.AA
                            : WcagLevel.Fail,
            LargeTextLevel = ratio >= 4.5 ? WcagLevel.AAA
                           : ratio >= 3.0 ? WcagLevel.AA_Large
                           : WcagLevel.Fail,
            UiComponentLevel = ratio >= 3.0 ? WcagLevel.AA
                             : WcagLevel.Fail
        };
    }
}
