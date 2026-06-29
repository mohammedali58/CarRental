using CarRental.Application.Interfaces;
using CarRental.Application.Services;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Exceptions;
using CarRental.Domain.Interfaces;
using CarRental.Domain.Services;
using FluentAssertions;

namespace CarRental.Tests.Services;

public class RentalServiceTests
{
    private static readonly DateTime PickupDate =
     new(2026, 1, 1, 9, 0, 0);

    private static readonly DateTime ReturnDate =
        new(2026, 1, 4, 17, 0, 0);

    private static IRentalService CreateService()
    {
        return new RentalService(
        [
            new SmallCarPriceCalculator(),
            new CombiPriceCalculator(),
            new TruckPriceCalculator()
        ]);
    }

    private static Rental CreatePickup(
        IRentalService service,
        CarCategory category = CarCategory.SmallCar)
    {
        return service.RegisterPickup(
            bookingNumber: "B001",
            registrationNumber: "ABC123",
            socialSecurityNumber: "19900101-1234",
            category: category,
            pickupDate: PickupDate,
            pickupMeterReading: 1000);
    }

    [Fact]
    public void RegisterPickup_ShouldCreateRental()
    {
        // Arrange
        var service = CreateService();

        // Act
        var rental = CreatePickup(service);

        // Assert
        rental.Should().NotBeNull();

        rental.BookingNumber.Should().Be("B001");
        rental.Category.Should().Be(CarCategory.SmallCar);
        rental.PickupMeterReading.Should().Be(1000);
        rental.ReturnDate.Should().BeNull();
    }

    [Fact]
    public void RegisterPickup_ShouldThrow_WhenBookingAlreadyExists()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        Action action = () =>
            CreatePickup(service);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void RegisterReturn_ShouldCalculatePrice_ForSmallCar()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        var rental = service.RegisterReturn(
            bookingNumber: "B001",
            returnDate: ReturnDate,
            returnMeterReading: 1200,
            baseDayRental: 500,
            baseKmPrice: 2);

        // Assert
        rental.TotalPrice.Should().Be(1500m);
        rental.ReturnMeterReading.Should().Be(1200);
        rental.ReturnDate.Should().Be(ReturnDate);
    }

    [Fact]
    public void RegisterReturn_ShouldCalculatePrice_ForCombi()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service, CarCategory.Combi);

        // Act
        var rental = service.RegisterReturn(
            bookingNumber: "B001",
            returnDate: ReturnDate,
            returnMeterReading: 1100,
            baseDayRental: 500,
            baseKmPrice: 2);

        // Assert
        rental.TotalPrice.Should().Be(2150m);
    }

    [Fact]
    public void RegisterReturn_ShouldCalculatePrice_ForTruck()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service, CarCategory.Truck);

        // Act
        var rental = service.RegisterReturn(
            bookingNumber: "B001",
            returnDate: ReturnDate,
            returnMeterReading: 1100,
            baseDayRental: 500,
            baseKmPrice: 2);

        // Assert
        rental.TotalPrice.Should().Be(2550m);
    }

    [Fact]
    public void RegisterReturn_ShouldThrow_WhenBookingDoesNotExist()
    {
        // Arrange
        var service = CreateService();

        // Act
        Action action = () =>
            service.RegisterReturn(
                bookingNumber: "UNKNOWN",
                returnDate: ReturnDate,
                returnMeterReading: 1000,
                baseDayRental: 500,
                baseKmPrice: 2);

        // Assert
        action.Should()
            .Throw<BusinessException>()
            .WithMessage("*not found*");
    }
    [Fact]
    public void RegisterReturn_ShouldThrow_WhenRentalAlreadyReturned()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        service.RegisterReturn(
            bookingNumber: "B001",
            returnDate: ReturnDate,
            returnMeterReading: 1200,
            baseDayRental: 500,
            baseKmPrice: 2);

        // Act
        Action action = () =>
            service.RegisterReturn(
                bookingNumber: "B001",
                returnDate: ReturnDate.AddDays(1),
                returnMeterReading: 1300,
                baseDayRental: 500,
                baseKmPrice: 2);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void RegisterReturn_ShouldThrow_WhenReturnMeterReadingIsLessThanPickupMeterReading()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        Action action = () =>
            service.RegisterReturn(
                bookingNumber: "B001",
                returnDate: ReturnDate,
                returnMeterReading: 900,
                baseDayRental: 500,
                baseKmPrice: 2);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void RegisterReturn_ShouldThrow_WhenReturnDateIsBeforePickupDate()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        Action action = () =>
            service.RegisterReturn(
                bookingNumber: "B001",
                returnDate: PickupDate.AddDays(-1),
                returnMeterReading: 1200,
                baseDayRental: 500,
                baseKmPrice: 2);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void RegisterReturn_ShouldCountSameDayRentalAsOneDay()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        var rental = service.RegisterReturn(
            bookingNumber: "B001",
            returnDate: PickupDate,
            returnMeterReading: 1000,
            baseDayRental: 500,
            baseKmPrice: 2);

        // Assert
        rental.TotalPrice.Should().Be(500m);
    }

    [Fact]
    public void RegisterReturn_ShouldThrow_WhenBaseDayRentalIsZero()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        Action action = () =>
            service.RegisterReturn(
                bookingNumber: "B001",
                returnDate: ReturnDate,
                returnMeterReading: 1200,
                baseDayRental: 0,
                baseKmPrice: 2);

        // Assert
        action.Should().Throw<BusinessException>();
    }

    [Fact]
    public void RegisterReturn_ShouldThrow_WhenBaseKmPriceIsNegative()
    {
        // Arrange
        var service = CreateService();

        CreatePickup(service);

        // Act
        Action action = () =>
            service.RegisterReturn(
                bookingNumber: "B001",
                returnDate: ReturnDate,
                returnMeterReading: 1200,
                baseDayRental: 500,
                baseKmPrice: -1);

        // Assert
        action.Should().Throw<BusinessException>();
    }
}
