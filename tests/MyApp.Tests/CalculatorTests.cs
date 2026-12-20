using MyApp;

namespace MyApp.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_PositiveNumbers_ReturnsSum()
    {
        Assert.Equal(5, Calculator.Add(2, 3));
    }

    [Fact]
    public void Add_WithZero_ReturnsSameNumber()
    {
        Assert.Equal(7, Calculator.Add(7, 0));
    }

    [Fact]
    public void Add_NegativeNumbers_ReturnsSum()
    {
        Assert.Equal(-5, Calculator.Add(-2, -3));
    }
}
