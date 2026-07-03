using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IBookingService
{
    IEnumerable<Booking> FilterBookings(IEnumerable<Booking> bookings);
}