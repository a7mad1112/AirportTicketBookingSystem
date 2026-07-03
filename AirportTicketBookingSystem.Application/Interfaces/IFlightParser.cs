using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IFlightParser
{
    IEnumerable<Flight> Parse(string filePath);
}