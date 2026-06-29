using CarRental.Domain.Enums;
using CarRental.Domain.Services;
using FluentAssertions;

namespace CarRental.Tests.Pricing;

public class TruckPriceCalculatorTests
{
    [Fact]
    public void CalculatePrice_ShouldReturnCorrectPrice()
    {
        // Arrange
        var calculator = new TruckPriceCalculator();

        // Act
        var price = calculator.CalculatePrice(
            baseDayRental: 500,
            baseKmPrice: 2,
            numberOfDays: 3,
            numberOfKm: 100);

        // Assert
        price.Should().Be(2550m);
    }

    [Fact]
    public void Category_ShouldBeTruck()
    {
        // Arrange
        var calculator = new TruckPriceCalculator();

        // Assert
        calculator.Category.Should().Be(CarCategory.Truck);
    }
}