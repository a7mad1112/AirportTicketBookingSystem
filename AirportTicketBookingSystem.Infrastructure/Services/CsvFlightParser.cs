using System.Globalization;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;
using CsvHelper;
using CsvHelper.Configuration;

namespace AirportTicketBookingSystem.Infrastructure.Services;

public class CsvFlightParser : IFlightParser
{
    public IEnumerable<Flight> Parse(string filePath)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        return csv.GetRecords<Flight>().ToList();
    }
}