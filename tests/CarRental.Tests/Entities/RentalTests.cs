using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Exceptions;
using FluentAssertions;

namespace CarRental.Tests.Entities;

public class RentalTests
{
    [Fact]
    public void ReturnCar_ShouldUpdateRentalInformation()
    {
        // Arrange
        var rental = new Rental(
            "B001",
            "ABC123",
            "19900101-1234",
            CarCategory.SmallCar,
            new DateTime(2026, 1, 1),
            1000);

        // Act
        rental.CompleteRental(
            new DateTime(2026, 1, 3),
            1200,
            1000m);

        // Assert
        rental.ReturnDate.Should().Be(new DateTime(2026, 1, 3));
        rental.ReturnMeterReading.Should().Be(1200);
        rental.TotalPrice.Should().Be(1000m);
    }

    [Fact]
    public void ReturnCar_ShouldThrow_WhenRentalAlreadyReturned()
    {
        // Arrange
        var rental = new Rental(
            "B001",
            "ABC123",
            "19900101-1234",
            CarCategory.SmallCar,
            new DateTime(2026, 1, 1),
            1000);

        rental.CompleteRental(
            new DateTime(2026, 1, 2),
            1100,
            500m);

        // Act
        Action action = () =>
            rental.CompleteRental(
                new DateTime(2026, 1, 3),
                1200,
                1000m);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void ReturnCar_ShouldThrow_WhenReturnMeterReadingIsLessThanPickupMeterReading()
    {
        // Arrange
        var rental = new Rental(
            "B001",
            "ABC123",
            "19900101-1234",
            CarCategory.SmallCar,
            new DateTime(2026, 1, 1),
            1000);

        // Act
        Action action = () =>
            rental.CompleteRental(
                new DateTime(2026, 1, 2),
                900,
                500m);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void ReturnCar_ShouldThrow_WhenReturnDateIsBeforePickupDate()
    {
        // Arrange
        var rental = new Rental(
            "B001",
            "ABC123",
            "19900101-1234",
            CarCategory.SmallCar,
            new DateTime(2026, 1, 2),
            1000);

        // Act
        Action action = () =>
            rental.CompleteRental(
                new DateTime(2026, 1, 1),
                1200,
                500m);

        // Assert
        action.Should().Throw<BusinessException>();
    }
}