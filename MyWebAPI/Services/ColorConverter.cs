using System.Globalization;
using System.Text.RegularExpressions;

namespace MyWebAPI.Services;

public class ColorConverter
{
    private static readonly Regex HexRegex = new(@"^#?([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$", RegexOptions.Compiled);

    public (int R, int G, int B) ToRgb(string hex)
    {
        if (hex == null)
            throw new ArgumentNullException(nameof(hex), "HEX рядок не може бути null.");

        var trimmed = hex.Trim();
        if (!HexRegex.IsMatch(trimmed))
            throw new FormatException($"Некоректний формат HEX кольору: '{hex}'.");

        if (trimmed.StartsWith('#'))
            trimmed = trimmed[1..];

        if (trimmed.Length == 3)
        {
            trimmed = string.Concat(trimmed[0], trimmed[0], trimmed[1], trimmed[1], trimmed[2], trimmed[2]);
        }

        int r = int.Parse(trimmed.Substring(0, 2), NumberStyles.HexNumber);
        int g = int.Parse(trimmed.Substring(2, 2), NumberStyles.HexNumber);
        int b = int.Parse(trimmed.Substring(4, 2), NumberStyles.HexNumber);

        return (r, g, b);
    }

    public string ToHex(int r, int g, int b, bool includeHash = true)
    {
        if (r < 0 || r > 255)
            throw new ArgumentOutOfRangeException(nameof(r), r, "R має бути в діапазоні 0..255.");
        if (g < 0 || g > 255)
            throw new ArgumentOutOfRangeException(nameof(g), g, "G має бути в діапазоні 0..255.");
        if (b < 0 || b > 255)
            throw new ArgumentOutOfRangeException(nameof(b), b, "B має бути в діапазоні 0..255.");

        string hex = $"{r:X2}{g:X2}{b:X2}";
        return includeHash ? $"#{hex}" : hex;
    }

    public bool IsValidHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            return false;

        return HexRegex.IsMatch(hex.Trim());
    }

    public (int R, int G, int B) InvertColor(string hex)
    {
        var (r, g, b) = ToRgb(hex);
        return (255 - r, 255 - g, 255 - b);
    }

    public double GetRelativeLuminance(string hex)
    {
        var (r, g, b) = ToRgb(hex);
        return Math.Round((0.2126 * r + 0.7152 * g + 0.0722 * b) / 255.0, 4);
    }
}
