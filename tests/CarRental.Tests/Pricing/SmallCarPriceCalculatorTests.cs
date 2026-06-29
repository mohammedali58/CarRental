using CarRental.Domain.Services;
using FluentAssertions;

namespace CarRental.Tests.Pricing;

public class SmallCarPriceCalculatorTests
{
    [Fact]
    public void CalculatePrice_ShouldReturnCorrectPrice()
    {
        // Arrange
        var calculator = new SmallCarPriceCalculator();

        // Act
        var price = calculator.CalculatePrice(
            baseDayRental: 500,
            baseKmPrice: 2,
            numberOfDays: 3,
            numberOfKm: 100);

        // Assert
        price.Should().Be(1500m);
    }

    [Fact]
    public void Category_ShouldBeSmallCar()
    {
        // Arrange
        var calculator = new SmallCarPriceCalculator();

        // Assert
        calculator.Category.Should().Be(CarRental.Domain.Enums.CarCategory.SmallCar);
    }
}