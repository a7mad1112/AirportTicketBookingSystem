using AirportTicketBookingSystem.Application.Classes;
using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.UI;

class Program
{
    static void Main(string[] args)
    {

        var metadataService = new MetadataService();

        var flightRules = metadataService.GetValidationRules<Booking>();

        Console.WriteLine("Hello World!");
        foreach (var rule in flightRules)
        {
            Console.WriteLine($"* {rule.Key}:");
            Console.WriteLine($"    {rule.Value}");
            Console.WriteLine();
        }
        
    }
}