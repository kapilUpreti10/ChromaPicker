using System.Text.RegularExpressions;

namespace Chromapick.Core.Validation;

public static class ColorValidator
{
    private static readonly Regex HexStrict = new(@"^#([0-9a-fA-F]{3}|[0-9a-fA-F]{4}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$", RegexOptions.Compiled);
    private static readonly Regex RgbStrict = new(@"^rgba?\(\s*(\d{1,3})\s*,\s*(\d{1,3})\s*,\s*(\d{1,3})(?:\s*,\s*([0-1]?\.?\d+|\d+))?\s*\)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex HslStrict = new(@"^hsla?\(\s*(\d{1,3}(?:\.\d+)?)\s*,\s*(\d{1,3}(?:\.\d+)?)\s*%\s*,\s*(\d{1,3}(?:\.\d+)?)\s*%(?:\s*,\s*([0-1]?\.?\d+|\d+))?\s*\)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsValidHex(string? input) =>
        !string.IsNullOrWhiteSpace(input) && HexStrict.IsMatch(input.Trim());

    public static bool IsValidRgb(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        var match = RgbStrict.Match(input.Trim());
        if (!match.Success) return false;

        return byte.TryParse(match.Groups[1].Value, out _) &&
               byte.TryParse(match.Groups[2].Value, out _) &&
               byte.TryParse(match.Groups[3].Value, out _);
    }

    public static bool IsValidHsl(string? input) =>
        !string.IsNullOrWhiteSpace(input) && HslStrict.IsMatch(input.Trim());

    public static bool IsValidColorString(string? input) =>
        !string.IsNullOrWhiteSpace(input) && ColorConverter.TryParse(input, out _);
}
