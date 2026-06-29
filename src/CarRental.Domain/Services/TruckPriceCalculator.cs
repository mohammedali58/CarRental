using CarRental.Domain.Enums;
using CarRental.Domain.Interfaces;

namespace CarRental.Domain.Services;

public  class TruckPriceCalculator : IPriceCalculator
{
    public CarCategory Category => CarCategory.Truck;

    public decimal CalculatePrice(
        decimal baseDayRental,
        decimal baseKmPrice,
        int numberOfDays,
        int numberOfKm)
        => (baseDayRental * numberOfDays * 1.5m)
         + (baseKmPrice * numberOfKm * 1.5m);
}