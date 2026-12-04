using Chromapick.Core;
using Chromapick.Core.Models;

namespace Chromapick.Tests;

public class GradientGeneratorTests
{
    [Fact]
    public void ToCss_UsesDirectionAndColors()
    {
        var gradient = GradientGenerator.Create(
            ColorConverter.FromRgb(255, 0, 0),
            ColorConverter.FromRgb(0, 0, 255),
            GradientDirection.Bottom);

        Assert.Equal("linear-gradient(180deg, #FF0000, #0000FF)", GradientGenerator.ToCss(gradient));
    }

    [Fact]
    public void ToJson_ContainsDeveloperExportFields()
    {
        var gradient = GradientGenerator.Create(ColorConverter.FromRgb(0, 0, 0), ColorConverter.FromRgb(255, 255, 255));
        var json = GradientGenerator.ToJson(gradient);

        Assert.Contains("linear-gradient", json);
        Assert.Contains("#000000", json);
        Assert.Contains("#FFFFFF", json);
    }
}
