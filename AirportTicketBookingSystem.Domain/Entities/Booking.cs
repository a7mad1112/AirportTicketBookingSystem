using System.ComponentModel.DataAnnotations;
using AirportTicketBookingSystem.Domain.Enums;

namespace AirportTicketBookingSystem.Domain.Entities;

public class Booking
{
    [Required(ErrorMessage = "Booking ID is required.")]
    [Display(Name = "Booking ID")]
    public Guid? Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Flight ID is required.")]
    [Display(Name = "Flight ID")]
    public Guid? FlightId { get; set; }

    [Required(ErrorMessage = "Passenger ID is required.")]
    [Display(Name = "Passenger ID")]
    public Guid? PassengerId { get; set; }

    [Required(ErrorMessage = "Flight Class is required.")]
    [Display(Name = "Flight Class")]
    public FlightClass? FlightClass { get; set; }
}