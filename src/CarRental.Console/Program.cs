using Microsoft.Extensions.DependencyInjection;

namespace CarRental.ConsoleApp;

internal static class Program
{
    private static void Main()
    {
        var services = new ServiceCollection();

        services.AddCarRental();

        using var provider = services.BuildServiceProvider();

        var consoleMenu = provider.GetRequiredService<ConsoleMenu>();

        consoleMenu.Run();
    }
}