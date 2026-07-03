using System.Globalization;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;
using CsvHelper;
using CsvHelper.Configuration;

namespace AirportTicketBookingSystem.Infrastructure.Services;

public class CsvParser<T> : IParser<T>
{
    public IEnumerable<T> Parse(string filePath)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        return csv.GetRecords<T>().ToList();
    }
}