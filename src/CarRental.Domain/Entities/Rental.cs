using CarRental.Domain.Enums;
using CarRental.Domain.Exceptions;

namespace CarRental.Domain.Entities;

/// <summary>
/// Represents a car rental.
/// </summary>
public class Rental
{
    public string BookingNumber { get; }

    public string RegistrationNumber { get; }

    public string SocialSecurityNumber { get; }

    public CarCategory Category { get; }

    public DateTime PickupDate { get; }

    public int PickupMeterReading { get; }

    public DateTime? ReturnDate { get; private set; }

    public int? ReturnMeterReading { get; private set; }

    public decimal TotalPrice { get; private set; }

    public Rental(
        string bookingNumber,
        string registrationNumber,
        string socialSecurityNumber,
        CarCategory category,
        DateTime pickupDate,
        int pickupMeterReading)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bookingNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(registrationNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(socialSecurityNumber);

        if (pickupMeterReading < 0)
            throw new BusinessException("Pickup meter reading cannot be negative.");

        BookingNumber = bookingNumber;
        RegistrationNumber = registrationNumber;
        SocialSecurityNumber = socialSecurityNumber;
        Category = category;
        PickupDate = pickupDate;
        PickupMeterReading = pickupMeterReading;
    }

    public void CompleteRental(
        DateTime returnDate,
        int returnMeterReading,
        decimal totalPrice)
    {
        if (ReturnDate.HasValue)
            throw new BusinessException("Rental has already been returned.");

        if (returnDate < PickupDate)
            throw new BusinessException("Return date cannot be before pickup date.");

        if (returnMeterReading < PickupMeterReading)
            throw new BusinessException("Return meter reading cannot be less than pickup meter reading.");

        if (totalPrice < 0)
            throw new BusinessException("Total price cannot be negative.");

        ReturnDate = returnDate;
        ReturnMeterReading = returnMeterReading;
        TotalPrice = totalPrice;
    }
}