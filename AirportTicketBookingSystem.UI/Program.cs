using AirportTicketBookingSystem.Application.Classes;
using AirportTicketBookingSystem.Application.DTOs;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Application.Services;
using AirportTicketBookingSystem.Domain.Entities;
using AirportTicketBookingSystem.Domain.Enums;
using AirportTicketBookingSystem.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AirportTicketBookingSystem.UI;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddSingleton<IMetadataService, MetadataService>();
        services.AddSingleton(typeof(IParser<>), typeof(CsvParser<>));
        services.AddSingleton<IBatchUploadService, BatchUploadService>();
        services.AddSingleton<IBookingService, BookingService>();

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
                    var filterService = serviceProvider.GetRequiredService<IBookingService>();
                    var dto = new BookingFilterDTO();

                    Console.WriteLine("--- Enter Filter Criteria (Type Enter to skip) ---");

                    var flightIdInput = GetInput("Flight ID (Guid): ");
                    if (Guid.TryParse(flightIdInput, out var fId))
                        dto.FlightId = fId;

                    var minPriceInput = GetInput("Min Price: ");
                    if (decimal.TryParse(minPriceInput, out var min))
                        dto.MinPrice = min;

                    var maxPriceInput = GetInput("Max Price: ");
                    if (decimal.TryParse(maxPriceInput, out var max))
                        dto.MaxPrice = max;

                    dto.DepartureCountry = GetInput("Departure Country: ");
                    dto.DestinationCountry = GetInput("Destination Country: ");

                    var dateInput = GetInput("Departure Date (yyyy-MM-dd): ");
                    if (DateTime.TryParse(dateInput, out var date))
                        dto.DepartureDate = date;

                    dto.DepartureAirport = GetInput("Departure Airport: ");
                    dto.ArrivalAirport = GetInput("Arrival Airport: ");

                    var passengerIdInput = GetInput("Passenger ID (Guid): ");
                    if (Guid.TryParse(passengerIdInput, out var pId))
                        dto.PassengerId = pId;

                    Console.Write("Flight Class (0: Economy, 1: Business, 2: First): ");
                    var classInput = Console.ReadLine();
                    if (Enum.TryParse<FlightClass>(classInput, out var fClass))
                        dto.FlightClass = fClass;

                    var filtered = filterService.FilterBookings(dto);

                    Console.WriteLine($"--- Found {filtered.Count()} bookings ---");
                    foreach (var b in filtered)
                    {
                        Console.WriteLine($"Booking ID: {b.Id} | Flight ID: {b.FlightId} | Passenger: {b.PassengerId}");
                    }

                    break;
                case "2":
                    var batchService = serviceProvider.GetRequiredService<IBatchUploadService>();
                    (bool IsUploaded, List<string> Errors) result = batchService.UploadFlights("bad_flights.csv");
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

    static string? GetInput(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input;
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