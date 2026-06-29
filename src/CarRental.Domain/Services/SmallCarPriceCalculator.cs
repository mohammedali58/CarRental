using CarRental.Domain.Enums;
using CarRental.Domain.Interfaces;

namespace CarRental.Domain.Services;

public  class SmallCarPriceCalculator : IPriceCalculator
{
    public CarCategory Category => CarCategory.SmallCar;

    public decimal CalculatePrice(
        decimal baseDayRental,
        decimal baseKmPrice,
        int numberOfDays,
        int numberOfKm)
        => baseDayRental * numberOfDays;
}