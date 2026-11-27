using MyWebAPI.Services;
using MyWebAPI.Tests.TestData;
using Xunit;

namespace MyWebAPI.Tests;

public class Task1_ColorConverterTests
{
    private readonly ColorConverter _converter;

    public Task1_ColorConverterTests()
    {
        _converter = new ColorConverter();
    }

    [Fact]
    public void ToRgb_WithStandardHex_ReturnsExpectedRgb()
    {
        string hex = "#FF0000";

        var result = _converter.ToRgb(hex);

        Assert.Equal((255, 0, 0), result);
    }

    [Fact]
    public void ToHex_WithWhiteColor_ReturnsHashFFFFFF()
    {
        int r = 255, g = 255, b = 255;

        string hex = _converter.ToHex(r, g, b, includeHash: true);

        Assert.NotNull(hex);
        Assert.StartsWith("#", hex);
        Assert.Equal("#FFFFFF", hex);
    }

    [Fact]
    public void ToHex_WithoutHash_ReturnsPlainString()
    {
        int r = 0, g = 0, b = 0;

        string hex = _converter.ToHex(r, g, b, includeHash: false);

        Assert.False(hex.StartsWith("#"));
        Assert.Equal("000000", hex);
    }

    [Fact]
    public void ToRgb_NullString_ThrowsArgumentNullException()
    {
        string? nullHex = null;

        var ex = Assert.Throws<ArgumentNullException>(() => _converter.ToRgb(nullHex!));
        Assert.Equal("hex", ex.ParamName);
    }

    [Fact]
    public void InvertColor_WithBlack_ReturnsWhite()
    {
        string blackHex = "#000000";

        var inverted = _converter.InvertColor(blackHex);

        Assert.Equal((255, 255, 255), inverted);
    }

    [Fact]
    public void GetRelativeLuminance_WhiteColor_ReturnsMaximumOne()
    {
        string whiteHex = "#FFFFFF";

        double luminance = _converter.GetRelativeLuminance(whiteHex);

        Assert.Equal(1.0, luminance, precision: 2);
        Assert.InRange(luminance, 0.0, 1.0);
    }

    [Fact]
    public void GetRelativeLuminance_BlackColor_ReturnsMinimumZero()
    {
        string blackHex = "#000000";

        double luminance = _converter.GetRelativeLuminance(blackHex);

        Assert.Equal(0.0, luminance);
        Assert.InRange(luminance, 0.0, 1.0);
    }

    [Theory]
    [InlineData(255, 0, 0, "#FF0000")]
    [InlineData(0, 255, 0, "#00FF00")]
    [InlineData(0, 0, 255, "#0000FF")]
    [InlineData(128, 128, 128, "#808080")]
    [InlineData(18, 52, 86, "#123456")]
    public void ToHex_ValidRgb_ReturnsExpectedHex(int r, int g, int b, string expectedHex)
    {
        string result = _converter.ToHex(r, g, b);

        Assert.Equal(expectedHex, result);
    }

    [Theory]
    [InlineData("#FFF", true)]
    [InlineData("#ffffff", true)]
    [InlineData("#123456", true)]
    [InlineData("AABBCC", true)]
    [InlineData("123", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    [InlineData("#12", false)]
    [InlineData("#12345", false)]
    [InlineData("#1234567", false)]
    [InlineData("#GGGGGG", false)]
    public void IsValidHex_VariousInputs_ReturnsExpectedBoolean(string? hex, bool expected)
    {
        bool isValid = _converter.IsValidHex(hex);

        if (expected)
            Assert.True(isValid);
        else
            Assert.False(isValid);
    }

    [Theory]
    [InlineData(-1, 100, 100, "r")]
    [InlineData(256, 100, 100, "r")]
    [InlineData(100, -5, 100, "g")]
    [InlineData(100, 300, 100, "g")]
    [InlineData(100, 100, -10, "b")]
    [InlineData(100, 100, 999, "b")]
    public void ToHex_OutOfRangeComponents_ThrowsArgumentOutOfRangeException(int r, int g, int b, string expectedParam)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _converter.ToHex(r, g, b));
        Assert.Equal(expectedParam, exception.ParamName);
    }

    [Theory]
    [InlineData("#12")]
    [InlineData("#12345")]
    [InlineData("#1234567")]
    [InlineData("#ZZZZZZ")]
    [InlineData("invalid-hex")]
    public void ToRgb_MalformedHex_ThrowsFormatException(string malformedHex)
    {
        Assert.Throws<FormatException>(() => _converter.ToRgb(malformedHex));
    }

    [Theory]
    [MemberData(nameof(HexColorMemberData.ValidColorTuples), MemberType = typeof(HexColorMemberData))]
    public void ToRgb_WithMemberData_ReturnsExpectedRgb(string hex, int expectedR, int expectedG, int expectedB)
    {
        var (r, g, b) = _converter.ToRgb(hex);

        Assert.Equal(expectedR, r);
        Assert.Equal(expectedG, g);
        Assert.Equal(expectedB, b);
    }

    [Theory]
    [MemberData(nameof(HexColorMemberData.InvalidHexStrings), MemberType = typeof(HexColorMemberData))]
    public void ToRgb_InvalidHexStringsFromMemberData_ThrowsFormatException(string invalidHex)
    {
        Assert.Throws<FormatException>(() => _converter.ToRgb(invalidHex));
    }

    [Theory]
    [ClassData(typeof(HexColorClassData))]
    public void ToRgb_WithClassData_ReturnsExpectedRgb(string hex, int expectedR, int expectedG, int expectedB)
    {
        var result = _converter.ToRgb(hex);

        Assert.Equal((expectedR, expectedG, expectedB), result);
    }
}
