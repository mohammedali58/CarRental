using CarRental.Application.Interfaces;
using CarRental.Domain.Enums;
using CarRental.Domain.Exceptions;

namespace CarRental.ConsoleApp;

public  class ConsoleMenu
{
    private readonly IRentalService _rentalService;

    public ConsoleMenu(IRentalService rentalService)
    {
        _rentalService = rentalService ?? throw new ArgumentNullException(nameof(rentalService));
    }

    public void Run()
    {
        Console.Clear();

        Console.WriteLine("====================================");
        Console.WriteLine("        CAR RENTAL SYSTEM");
        Console.WriteLine("====================================");
        Console.WriteLine();

        try
        {
            RegisterPickup();

            Console.WriteLine();
            Console.WriteLine("------------------------------------");
            Console.WriteLine();

            RegisterReturn();
        }
        catch (BusinessException ex)
        {
            WriteError(ex.Message);
        }
        catch (Exception ex)
        {
            WriteError(ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    private void RegisterPickup()
    {
        Console.WriteLine("REGISTER PICKUP");
        Console.WriteLine();

        Console.Write("Booking Number: ");
        var bookingNumber = ReadRequiredString();

        Console.Write("Registration Number: ");
        var registrationNumber = ReadRequiredString();

        Console.Write("Social Security Number: ");
        var socialSecurityNumber = ReadRequiredString();

        var category = ReadCategory();

        var pickupDate = ReadDate("Pickup Date (yyyy-MM-dd HH:mm): ");

        var pickupMeterReading = ReadPositiveInt("Pickup Meter Reading: ");

        _rentalService.RegisterPickup(
            bookingNumber,
            registrationNumber,
            socialSecurityNumber,
            category,
            pickupDate,
            pickupMeterReading);

        WriteSuccess("Pickup registered successfully.");
    }

    private void RegisterReturn()
    {
        Console.WriteLine("REGISTER RETURN");
        Console.WriteLine();

        Console.Write("Booking Number: ");
        var bookingNumber = ReadRequiredString();

        var returnDate = ReadDate("Return Date (yyyy-MM-dd HH:mm): ");

        var returnMeterReading = ReadPositiveInt("Return Meter Reading: ");

        var baseDayRental = ReadPositiveDecimal("Base Day Rental: ");

        var baseKmPrice = ReadPositiveDecimal("Base KM Price: ");

        var rental = _rentalService.RegisterReturn(
            bookingNumber,
            returnDate,
            returnMeterReading,
            baseDayRental,
            baseKmPrice);

        WriteSuccess("Rental completed successfully.");

        Console.WriteLine();
        Console.WriteLine("============= SUMMARY =============");
        Console.WriteLine($"Booking Number : {rental.BookingNumber}");
        Console.WriteLine($"Category       : {rental.Category}");
        Console.WriteLine($"Pickup Date    : {rental.PickupDate:g}");
        Console.WriteLine($"Return Date    : {rental.ReturnDate:g}");
        Console.WriteLine($"Pickup Meter   : {rental.PickupMeterReading}");
        Console.WriteLine($"Return Meter   : {rental.ReturnMeterReading}");
        Console.WriteLine($"Total Price    : {rental.TotalPrice:C}");
    }

    private static CarCategory ReadCategory()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Car Category");
            Console.WriteLine("1 - Small Car");
            Console.WriteLine("2 - Combi");
            Console.WriteLine("3 - Truck");
            Console.Write("> ");

            if (int.TryParse(Console.ReadLine(), out var value)
                && Enum.IsDefined(typeof(CarCategory), value))
            {
                return (CarCategory)value;
            }

            WriteWarning("Invalid category.");
        }
    }

    private static DateTime ReadDate(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (DateTime.TryParse(Console.ReadLine(), out var value))
                return value;

            WriteWarning("Invalid date.");
        }
    }

    private static int ReadPositiveInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out var value) && value >= 0)
                return value;

            WriteWarning("Invalid number.");
        }
    }

    private static decimal ReadPositiveDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out var value) && value >= 0)
                return value;

            WriteWarning("Invalid number.");
        }
    }

    private static string ReadRequiredString()
    {
        while (true)
        {
            var value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            WriteWarning("Value is required.");
        }
    }

    private static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine();
        Console.WriteLine(message);
        Console.ResetColor();
    }
}