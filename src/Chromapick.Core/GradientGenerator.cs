using System.Text.Json;
using Chromapick.Core.Models;

namespace Chromapick.Core;

public static class GradientGenerator
{
    public static GradientValue Create(ColorValue start, ColorValue end, GradientDirection direction = GradientDirection.Right)
    {
        return new GradientValue
        {
            Start = start,
            End = end,
            Direction = direction
        };
    }

    public static string ToCss(GradientValue gradient)
    {
        var angle = gradient.Direction switch
        {
            GradientDirection.Bottom => "180deg",
            GradientDirection.BottomRight => "135deg",
            GradientDirection.Left => "270deg",
            GradientDirection.TopLeft => "315deg",
            GradientDirection.Top => "0deg",
            GradientDirection.TopRight => "45deg",
            _ => "90deg"
        };

        return $"linear-gradient({angle}, {gradient.Start.Hex}, {gradient.End.Hex})";
    }

    public static string ToJson(GradientValue gradient)
    {
        return JsonSerializer.Serialize(new
        {
            type = "linear-gradient",
            direction = gradient.Direction.ToString(),
            css = ToCss(gradient),
            start = gradient.Start.Hex,
            end = gradient.End.Hex
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
