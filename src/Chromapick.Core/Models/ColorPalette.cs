using System.Text;
using System.Text.Json;

namespace Chromapick.Core.Models;

public sealed record PaletteItem
{
    public ColorValue Color { get; set; } = default!;
    public bool IsLocked { get; set; }

    public PaletteItem() { }

    public PaletteItem(ColorValue color, bool isLocked = false)
    {
        Color = color;
        IsLocked = isLocked;
    }
}

public sealed record ColorPalette
{
    public string Name { get; set; } = "Palette";
    public List<PaletteItem> Colors { get; set; } = new();

    public string ToCssVariables()
    {
        var sb = new StringBuilder();
        sb.AppendLine(":root {");
        for (int i = 0; i < Colors.Count; i++)
        {
            var cleanName = $"--color-{i + 1}";
            sb.AppendLine($"  {cleanName}: {Colors[i].Color.Hex};");
        }
        sb.Append('}');
        return sb.ToString();
    }

    public string ToJson()
    {
        var exportDto = new
        {
            name = Name,
            colors = Colors.Select(c => new
            {
                hex = c.Color.Hex,
                rgb = c.Color.Rgb.ToRgbString(),
                hsl = c.Color.Hsl.ToHslString()
            })
        };

        return JsonSerializer.Serialize(exportDto, new JsonSerializerOptions { WriteIndented = true });
    }
}
