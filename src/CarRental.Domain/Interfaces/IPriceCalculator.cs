using CarRental.Domain.Enums;

namespace CarRental.Domain.Interfaces;

public interface IPriceCalculator
{
    CarCategory Category { get; }

    decimal CalculatePrice(
        decimal baseDayRental,
        decimal baseKmPrice,
        int numberOfDays,
        int numberOfKm);
}