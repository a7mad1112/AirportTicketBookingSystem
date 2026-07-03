using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IParser<T>
{
    IEnumerable<T> Parse(string filePath);
}