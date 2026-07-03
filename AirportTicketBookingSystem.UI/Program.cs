using AirportTicketBookingSystem.Application.Classes;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Application.Services;
using AirportTicketBookingSystem.Domain.Entities;
using AirportTicketBookingSystem.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AirportTicketBookingSystem.UI;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddSingleton<IMetadataService, MetadataService>();
        services.AddSingleton<IFlightParser, CsvFlightParser>();
        services.AddSingleton<IBatchUploadService, BatchUploadService>();

        var serviceProvider = services.BuildServiceProvider();

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("=== Manager Menu ===");
            Console.WriteLine("1. Filter Bookings");
            Console.WriteLine("2. Batch Flights Upload");
            Console.WriteLine("3. Show Models Validation Rules");
            Console.WriteLine("4. Exit");
            Console.Write("Choice: ");

            string input = Console.ReadLine() ?? "";

            switch (input)
            {
                case "1":
                    Console.WriteLine("Filter logic..");
                    break;
                case "2":
                    var batchService = serviceProvider.GetRequiredService<IBatchUploadService>();
                    (bool IsUploaded, List<string> Errors) result = batchService.UploadFlights("good_flights.csv");
                    if (result.IsUploaded)
                    {
                        Console.WriteLine("Uploaded Flights Successfully!");
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                            Console.WriteLine(error);
                    }

                    break;
                case "3":
                    var metaService = serviceProvider.GetRequiredService<IMetadataService>();
                    ShowRulesFor<Flight>(metaService);
                    ShowRulesFor<Booking>(metaService);
                    ShowRulesFor<Passenger>(metaService);
                    break;
                case "4":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void ShowRulesFor<T>(IMetadataService service)
    {
        var rules = service.GetValidationRules<T>();

        Console.WriteLine($"--- Rules for {typeof(T).Name} ---");
        foreach (var rule in rules)
        {
            Console.WriteLine($"* {rule.Key}:");
            Console.WriteLine($"   {rule.Value}");
            Console.WriteLine();
        }
    }
}