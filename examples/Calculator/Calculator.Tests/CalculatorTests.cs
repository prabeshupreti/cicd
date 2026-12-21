using CalculatorApp;
using Xunit;

namespace CalculatorTests;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsSumForPositiveNumbers()
    {
        Assert.Equal(8, Calculator.Add(3, 5));
    }

    [Fact]
    public void Add_ReturnsSumForNegativeNumbers()
    {
        Assert.Equal(-8, Calculator.Add(-3, -5));
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        Assert.Equal(4, Calculator.Subtract(9, 5));
    }

    [Fact]
    public void Product_ReturnsProductForPositiveNumbers()
    {
        Assert.Equal(15, Calculator.Product(3, 5));
    }

    [Fact]
    public void Product_ReturnsProductForNegativeNumbers()
    {
        Assert.Equal(15, Calculator.Product(-3, -5));
    }

    [Fact]
    public void Product_ReturnsZeroWhenOneNumberIsZero()
    {
        Assert.Equal(0, Calculator.Product(0, 5));
    }
}
