namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IBatchUploadService
{
    (bool IsUploaded, List<String> Errors) UploadFlights(string filePath);
}