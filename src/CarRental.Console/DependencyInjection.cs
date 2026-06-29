using CarRental.Application.Interfaces;
using CarRental.Application.Services;
using CarRental.Domain.Interfaces;
using CarRental.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.ConsoleApp;

public static class DependencyInjection
{
    public static IServiceCollection AddCarRental(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<ConsoleMenu>();

        services.AddSingleton<IRentalService, RentalService>();

        services.AddSingleton<IPriceCalculator, SmallCarPriceCalculator>();
        services.AddSingleton<IPriceCalculator, CombiPriceCalculator>();
        services.AddSingleton<IPriceCalculator, TruckPriceCalculator>();

        return services;
    }
}