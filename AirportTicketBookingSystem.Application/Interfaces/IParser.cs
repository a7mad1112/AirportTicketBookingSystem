using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IParser<T>
{
    Task<IEnumerable<T>> Parse(string filePath);
}