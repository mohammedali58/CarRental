using CarRental.Application.Interfaces;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Exceptions;
using CarRental.Domain.Interfaces;

namespace CarRental.Application.Services;

public sealed class RentalService : IRentalService
{
    private readonly Dictionary<string, Rental> _rentals;

    private readonly IReadOnlyDictionary<CarCategory, IPriceCalculator> _calculators;

    public RentalService(IEnumerable<IPriceCalculator> calculators)
    {
        ArgumentNullException.ThrowIfNull(calculators);

        _rentals = new Dictionary<string, Rental>(StringComparer.OrdinalIgnoreCase);

        _calculators = calculators
            .GroupBy(c => c.Category)
            .ToDictionary(g => g.Key, g => g.Single());

        if (_calculators.Count != calculators.Count())
        {
            throw new InvalidOperationException(
                "Only one price calculator can be registered per car category.");
        }
    }

    public Rental RegisterPickup(
        string bookingNumber,
        string registrationNumber,
        string socialSecurityNumber,
        CarCategory category,
        DateTime pickupDate,
        int pickupMeterReading)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bookingNumber);

        if (_rentals.ContainsKey(bookingNumber))
        {
            throw new BusinessException(
                $"Booking '{bookingNumber}' already exists.");
        }

        var rental = new Rental(
            bookingNumber,
            registrationNumber,
            socialSecurityNumber,
            category,
            pickupDate,
            pickupMeterReading);

        _rentals.Add(rental.BookingNumber, rental);

        return rental;
    }

    public Rental RegisterReturn(
        string bookingNumber,
        DateTime returnDate,
        int returnMeterReading,
        decimal baseDayRental,
        decimal baseKmPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bookingNumber);

        if (baseDayRental <= 0)
        {
            throw new BusinessException("Base day rental must be greater than zero.");
        }

        if (baseKmPrice < 0)
        {
            throw new BusinessException("Base kilometer price cannot be negative.");
        }
        if (!_rentals.TryGetValue(bookingNumber, out var rental))
        {
            throw new BusinessException(
                $"Booking '{bookingNumber}' was not found.");
        }

        if (!_calculators.TryGetValue(rental.Category, out var calculator))
        {
            throw new BusinessException(
                $"No pricing strategy registered for '{rental.Category}'.");
        }

        var rentalDays = CalculateRentalDays(
                        rental.PickupDate,returnDate);
        if (returnMeterReading < rental.PickupMeterReading)
        {
            throw new BusinessException(
                "Return meter reading cannot be less than pickup meter reading.");
        }

        var drivenKilometers =
            returnMeterReading - rental.PickupMeterReading;


        var totalPrice = calculator.CalculatePrice(
            baseDayRental,
            baseKmPrice,
            rentalDays,
            drivenKilometers);

        rental.CompleteRental(
            returnDate,
            returnMeterReading,
            totalPrice);

        return rental;
    }
    private static int CalculateRentalDays(
    DateTime pickupDate,
    DateTime returnDate)
    {
        return Math.Max(1, (returnDate.Date - pickupDate.Date).Days);
    }
}