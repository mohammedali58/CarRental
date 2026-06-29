using CarRental.Domain.Enums;
using CarRental.Domain.Interfaces;

namespace CarRental.Domain.Services;

public  class CombiPriceCalculator : IPriceCalculator
{
    public CarCategory Category => CarCategory.Combi;

    public decimal CalculatePrice(
        decimal baseDayRental,
        decimal baseKmPrice,
        int numberOfDays,
        int numberOfKm)
        => (baseDayRental * numberOfDays * 1.3m)
         + (baseKmPrice * numberOfKm);
}