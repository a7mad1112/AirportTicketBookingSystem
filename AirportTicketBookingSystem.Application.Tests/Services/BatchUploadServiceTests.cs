using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Application.Services;
using AirportTicketBookingSystem.Domain.Entities;

using Moq;

namespace AirportTicketBookingSystem.Application.Tests.Services;

public class BatchUploadServiceTests
{
    private readonly Mock<IParser<Flight>> _parserMock;
    private readonly BatchUploadService _batchUploadService;

    public BatchUploadServiceTests()
    {
        _parserMock = new Mock<IParser<Flight>>();
        _batchUploadService = new BatchUploadService(_parserMock.Object);
    }

    [Fact]
    public async Task UploadFlights_WhenFlightsAreValid_ShouldReturnSuccess()
    {
        var validFlights = new List<Flight>
        {
            new Flight
            {
                Id = Guid.NewGuid(),
                DepartureCountry = "USA",
                DestinationCountry = "UK",
                DepartureDate = DateTime.UtcNow.AddDays(10),
                DepartureAirport = "JFK",
                ArrivalAirport = "LHR",
                BasePrice = 500
            }
        };

        _parserMock.Setup(p => p.Parse(It.IsAny<string>()))
            .ReturnsAsync(validFlights);

        var result = await _batchUploadService.UploadFlights("fake/fake-path.csv");

        Assert.True(result.IsUploaded);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task UploadFlights_WhenFlightIsInvalid_ShouldReturnErrors()
    {
        var invalidFlights = new List<Flight>
        {
            new Flight
            {
                Id = Guid.NewGuid(),
                // Missing DepartureCountry
                DestinationCountry = "UK",
                DepartureDate = DateTime.UtcNow.AddDays(-1), // Past date!
                DepartureAirport = "JFK",
                ArrivalAirport = "LHR",
                BasePrice = -50 // Invalid price!
            }
        };

        _parserMock.Setup(p => p.Parse(It.IsAny<string>()))
            .ReturnsAsync(invalidFlights);

        // Act
        var result = await _batchUploadService.UploadFlights("fake/path.csv");

        // Assert
        Assert.False(result.IsUploaded);
        Assert.NotEmpty(result.Errors);
        Assert.Contains(result.Errors, e => e.Contains("Departure Country is required."));
        Assert.Contains(result.Errors, e => e.Contains("Departure Date must be a future date."));
        Assert.Contains(result.Errors, e => e.Contains("Base Price must be between"));
    }
}
