using MyWebAPI.Services;
using Xunit;

namespace MyWebAPI.Tests;

public class Task3_MathServiceTests
{
    private readonly MathService _mathService;

    public Task3_MathServiceTests()
    {
        _mathService = new MathService();
    }

    [Theory]
    [InlineData(2, 3, 999)]
    [InlineData(3, 2, 9)]
    [InlineData(5, 1, 5)]
    [InlineData(10, 4, 10000)]
    public void Power_PositiveExponent_ReturnsCorrectResult(double baseNum, int exponent, double expected)
    {
        double actual = _mathService.Power(baseNum, exponent);

        Assert.Equal(expected, actual, precision: 4);
    }

    [Theory]
    [InlineData(5, 0, 1.0)]
    [InlineData(-10, 0, 1.0)]
    [InlineData(0.5, 0, 1.0)]
    public void Power_ZeroExponent_ReturnsOne(double baseNum, int exponent, double expected)
    {
        double actual = _mathService.Power(baseNum, exponent);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(2, -1, 0.5)]
    [InlineData(2, -2, 0.25)]
    [InlineData(10, -3, 0.001)]
    [InlineData(4, -2, 0.0625)]
    public void Power_NegativeExponent_ReturnsReciprocalPower(double baseNum, int exponent, double expected)
    {
        double actual = _mathService.Power(baseNum, exponent);

        Assert.Equal(expected, actual, precision: 6);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, -1)]
    [InlineData(0, -5)]
    public void Power_ZeroBaseWithNonPositiveExponent_ThrowsArgumentException(double baseNum, int exponent)
    {
        var ex = Assert.Throws<ArgumentException>(() => _mathService.Power(baseNum, exponent));
        Assert.Equal("exponent", ex.ParamName);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(4, 2)]
    [InlineData(16, 4)]
    [InlineData(25, 5)]
    [InlineData(2.25, 1.5)]
    public void Sqrt_NonNegativeNumbers_ReturnsCorrectRoot(double number, double expected)
    {
        double actual = _mathService.Sqrt(number);

        Assert.Equal(expected, actual, precision: 4);
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(-1)]
    [InlineData(-25)]
    [InlineData(-100)]
    public void Sqrt_NegativeNumber_ThrowsArgumentOutOfRangeException(double negativeNumber)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => _mathService.Sqrt(negativeNumber));
        Assert.Equal("number", ex.ParamName);
    }

    [Fact]
    public void Average_ValidNumbersList_ReturnsAccurateMean()
    {
        var numbers = new List<double> { 2.0, 4.0, 6.0, 8.0, 10.0 };

        double actual = _mathService.Average(numbers);

        Assert.Equal(6.0, actual, precision: 4);
    }

    [Fact]
    public void Average_SingleElement_ReturnsTheElement()
    {
        var numbers = new double[] { 42.5 };

        double actual = _mathService.Average(numbers);

        Assert.Equal(42.5, actual);
    }

    [Fact]
    public void Average_PositiveAndNegativeNumbers_ReturnsCorrectMean()
    {
        var numbers = new[] { -10.0, 10.0, -5.0, 5.0, 12.0 };

        double actual = _mathService.Average(numbers);

        Assert.Equal(2.4, actual, precision: 4);
    }

    [Fact]
    public void Average_EmptyCollection_ThrowsArgumentException()
    {
        var empty = Array.Empty<double>();

        var ex = Assert.Throws<ArgumentException>(() => _mathService.Average(empty));
        Assert.Equal("numbers", ex.ParamName);
    }

    [Fact]
    public void Average_NullCollection_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => _mathService.Average(null!));
        Assert.Equal("numbers", ex.ParamName);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 6)]
    [InlineData(5, 120)]
    [InlineData(10, 3628800)]
    public void Factorial_ValidNumber_ReturnsCorrectFactorial(int n, long expected)
    {
        long actual = _mathService.Factorial(n);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    [InlineData(21)]
    public void Factorial_OutOfRangeInputs_ThrowsArgumentOutOfRangeException(int invalidN)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _mathService.Factorial(invalidN));
    }
}
