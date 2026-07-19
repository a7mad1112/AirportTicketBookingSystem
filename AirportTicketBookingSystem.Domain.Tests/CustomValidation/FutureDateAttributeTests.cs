using System.ComponentModel.DataAnnotations;
using AirportTicketBookingSystem.Domain.CustomValidation;


namespace AirportTicketBookingSystem.Domain.Tests.CustomValidation;

public class FutureDateAttributeTests
{
    private readonly FutureDate _futureDateAttribute;
    private readonly ValidationContext _validationContext;

    public FutureDateAttributeTests()
    {
        _futureDateAttribute = new FutureDate { ErrorMessage = "The date should be in the future." };
        _validationContext = new ValidationContext(new object());
    }

    [Fact]
    public void IsValid_WhenDateIsInTheFuture_ShouldReturnSuccess()
    {
        var futureDate = DateTime.UtcNow.AddDays(1);

        var result = _futureDateAttribute.GetValidationResult(futureDate, _validationContext);

        Assert.Equal(ValidationResult.Success, result);
    }

    [Fact]
    public void IsValid_WhenDateIsInThePast_ShouldReturnValidationError()
    {
        var pastDate = DateTime.UtcNow.AddDays(-1);

        var result = _futureDateAttribute.GetValidationResult(pastDate, _validationContext);

        Assert.NotNull(result);
        Assert.Equal("The date should be in the future.", result!.ErrorMessage);
    }

    [Fact]
    public void IsValid_WhenDateIsNull_ShouldReturnSuccess()
    {
        DateTime? nullDate = null;

        var result = _futureDateAttribute.GetValidationResult(nullDate, _validationContext);

        Assert.Equal(ValidationResult.Success, result);
    }
}
