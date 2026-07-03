using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Infrastructure.Services;

public class BookingService : IBookingService
{
    public IEnumerable<Booking> FilterBookings(IEnumerable<Booking> bookings)
    {
        throw new NotImplementedException();
    }
}