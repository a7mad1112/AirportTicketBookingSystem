using System.Globalization;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;
using CsvHelper;
using CsvHelper.Configuration;

namespace AirportTicketBookingSystem.Infrastructure.Services;

public class CsvParser<T> : IParser<T>
{
    public async Task<IEnumerable<T>> Parse(string filePath)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = new List<T>();
        await foreach (var record in csv.GetRecordsAsync<T>())
        {
            records.Add(record);
        }

        return records;
    }
}