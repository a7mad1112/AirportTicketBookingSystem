namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IBatchUploadService
{
    Task<(bool IsUploaded, List<String> Errors)> UploadFlights(string filePath);
}