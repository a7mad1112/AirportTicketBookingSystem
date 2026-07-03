using AirportTicketBookingSystem.Application.Classes;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;
using AirportTicketBookingSystem.Application.Services;
using AirportTicketBookingSystem.Infrastructure.Services;

namespace AirportTicketBookingSystem.UI;

class Program
{
    static void Main(string[] args)
    {
        // var metadataService = new MetadataService();
        //
        // var flightRules = metadataService.GetValidationRules<Booking>();
        //
        // Console.WriteLine("Hello World!");
        // foreach (var rule in flightRules)
        // {
        //     Console.WriteLine($"* {rule.Key}:");
        //     Console.WriteLine($"    {rule.Value}");
        //     Console.WriteLine();
        // }


        IFlightParser parser = new CsvFlightParser();
        IBatchUploadService service = new BatchUploadService(parser);

        var result = service.UploadFlights("good_flights.csv");

        if (result.IsUploaded)
            Console.WriteLine("Upload Completeed");
        else
        {
            foreach (var error in result.Errors)
            {
                Console.WriteLine(error);
            }
        }
    }
}