using AirportTicketBookingSystem.Application.DTOs;
using AirportTicketBookingSystem.Domain.Entities;

namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IBookingService
{
    IEnumerable<Booking> FilterBookings(BookingFilterDTO rules);
}