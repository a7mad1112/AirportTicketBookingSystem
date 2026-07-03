using System.ComponentModel.DataAnnotations;

namespace AirportTicketBookingSystem.Domain.Entities;

public class Passenger
{
    [Display(Name = "Passenger ID")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Passenger Name is required.")]
    [Display(Name = "Passenger Name")]
    public string Name { get; set; }
}