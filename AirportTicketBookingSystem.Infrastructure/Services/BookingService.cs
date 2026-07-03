using AirportTicketBookingSystem.Application.DTOs;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Domain.Entities;
using AirportTicketBookingSystem.Domain.Enums;

namespace AirportTicketBookingSystem.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly IParser<Flight> _flightParser;
    private readonly IParser<Booking> _bookingParser;

    public BookingService(IParser<Flight> flightParser, IParser<Booking> bookingParser)
    {
        _flightParser = flightParser;
        _bookingParser = bookingParser;
    }

    public IEnumerable<Booking> FilterBookings(BookingFilterDTO rules)
    {
        var bookings = _bookingParser.Parse("bookings.csv");
        var flights = _flightParser.Parse("good_flights.csv");

        // Joining the data together
        var query = from b in bookings
            join f in flights on b.FlightId equals f.Id
            select new { Booking = b, Flight = f };

        if (rules.FlightId.HasValue)
            query = query.Where(x => x.Booking.FlightId == rules.FlightId);

        if (rules.PassengerId.HasValue)
            query = query.Where(x => x.Booking.PassengerId == rules.PassengerId);
        if (rules.FlightClass.HasValue)
            query = query.Where(x => x.Booking.FlightClass == rules.FlightClass);

        if (rules.MinPrice.HasValue)
            query = query.Where(x => x.Flight.BasePrice >= rules.MinPrice);

        if (rules.MaxPrice.HasValue)
            query = query.Where(x => x.Flight.BasePrice <= rules.MaxPrice);

        if (!string.IsNullOrWhiteSpace(rules.DepartureCountry))
            query = query.Where(x =>
                x.Flight.DepartureCountry.Equals(rules.DepartureCountry, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(rules.DestinationCountry))
            query = query.Where(x =>
                x.Flight.DestinationCountry.Equals(rules.DestinationCountry, StringComparison.OrdinalIgnoreCase));

        if (rules.DepartureDate.HasValue)
            query = query.Where(x => x.Flight.DepartureDate.Date == rules.DepartureDate.Value.Date);

        if (!string.IsNullOrWhiteSpace(rules.DepartureAirport))
            query = query.Where(x =>
                x.Flight.DepartureAirport.Equals(rules.DepartureAirport, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(rules.ArrivalAirport))
            query = query.Where(x =>
                x.Flight.ArrivalAirport.Equals(rules.ArrivalAirport, StringComparison.OrdinalIgnoreCase));
        return query.Select(x => x.Booking).ToList();
    }
}