namespace AirportTicketBookingSystem.Application.Interfaces;

public interface IMetadataService
{
    public Dictionary<string, string> GetValidationRules<T>();
}