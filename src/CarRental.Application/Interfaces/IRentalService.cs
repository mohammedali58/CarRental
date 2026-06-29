using CarRental.Domain.Entities;
using CarRental.Domain.Enums;

namespace CarRental.Application.Interfaces;

public interface IRentalService
{
    Rental RegisterPickup(
        string bookingNumber,
        string registrationNumber,
        string socialSecurityNumber,
        CarCategory category,
        DateTime pickupDate,
        int pickupMeterReading);

    Rental RegisterReturn(
        string bookingNumber,
        DateTime returnDate,
        int returnMeterReading,
        decimal baseDayRental,
        decimal baseKmPrice);
}