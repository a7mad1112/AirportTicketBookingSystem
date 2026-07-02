using System.ComponentModel.DataAnnotations;

namespace AirportTicketBookingSystem.Domain.CustomValidation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class FutureDate : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Null or empty values should typically be handled by the [Required] attribute
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success;
        }

        var date = (DateTime)value;
        if (date.ToUniversalTime() > DateTime.UtcNow)
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage ?? "The date and time must be in the future.");
    }
}