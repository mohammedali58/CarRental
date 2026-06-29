using CarRental.Domain.Enums;
using CarRental.Domain.Services;
using FluentAssertions;

namespace CarRental.Tests.Pricing;

public class CombiPriceCalculatorTests
{
    [Fact]
    public void CalculatePrice_ShouldReturnCorrectPrice()
    {
        // Arrange
        var calculator = new CombiPriceCalculator();

        // Act
        var price = calculator.CalculatePrice(
            baseDayRental: 500,
            baseKmPrice: 2,
            numberOfDays: 3,
            numberOfKm: 100);

        // Assert
        price.Should().Be(2150m);
    }

    [Fact]
    public void Category_ShouldBeCombi()
    {
        // Arrange
        var calculator = new CombiPriceCalculator();

        // Assert
        calculator.Category.Should().Be(CarCategory.Combi);
    }
}