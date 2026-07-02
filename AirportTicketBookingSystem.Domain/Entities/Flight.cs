using System.ComponentModel.DataAnnotations;
using AirportTicketBookingSystem.Domain.CustomValidation;

namespace AirportTicketBookingSystem.Domain.Entities;

public class Flight
{
    [Required(ErrorMessage = "Flight id is required.")]
    [Display(Name = "Flight ID")]
    public Guid? Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Departure Country is required.")]
    [Display(Name = "Departure Country")]
    public string DepartureCountry { get; set; }

    [Required(ErrorMessage = "Destination Country is required.")]
    [Display(Name = "Destination Country")]
    public string DestinationCountry { get; set; }

    [Required(ErrorMessage = "Departure Date is required.")]
    [FutureDate(ErrorMessage = "Departure Date must be a future date.")]
    [Display(Name = "Departure Date")]
    public DateTime? DepartureDate { get; set; }

    [Required(ErrorMessage = "Departure Airport is required.")]
    [Display(Name = "Departure Airport")]
    public string DepartureAirport { get; set; }

    [Required(ErrorMessage = "Arrival Airport is required.")]
    [Display(Name = "Arrival Airport")]
    public string ArrivalAirport { get; set; }

    [Required(ErrorMessage = "Base Price is required.")]
    [Range(1, 10000, ErrorMessage = "Base Price must be between $1 and $10,000.")]
    [Display(Name = "Base Price")]
    public decimal? BasePrice { get; set; }
}