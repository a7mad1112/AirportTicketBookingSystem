using System.ComponentModel.DataAnnotations;
using AirportTicketBookingSystem.Domain.Enums;

namespace AirportTicketBookingSystem.Domain.Entities;

public class Booking
{
    [Display(Name = "Booking ID")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Flight ID")]
    public Guid FlightId { get; set; }

    [Display(Name = "Passenger ID")]
    public Guid PassengerId { get; set; }

    [Display(Name = "Flight Class")]
    public FlightClass FlightClass { get; set; }
}