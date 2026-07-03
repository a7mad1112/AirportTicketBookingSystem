using System.ComponentModel.DataAnnotations;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Application.Services;

public class BatchUploadService : IBatchUploadService
{
    private readonly IParser<Flight> _parser;

    public BatchUploadService(IParser<Flight> parser)
    {
        _parser = parser;
    }

    public (bool IsUploaded, List<string> Errors) UploadFlights(string filePath)
    {
        var errors = new List<string>();
        var flights = _parser.Parse(filePath);

        // validate the parsed objects
        int row = 1;
        foreach (var flight in flights)
        {
            var results = new List<ValidationResult>();
            if (!Validator.TryValidateObject(flight, new ValidationContext(flight), results, true))
            {
                foreach (var err in results) errors.Add($"Row {row}: {err.ErrorMessage}");
            }
            row++;
        }
        return (errors.Count == 0, errors);
    }
}