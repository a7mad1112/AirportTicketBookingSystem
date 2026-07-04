using AirportTicketBookingSystem.Application.Classes;
using AirportTicketBookingSystem.Application.Interfaces;
using AirportTicketBookingSystem.Application.Services;
using AirportTicketBookingSystem.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AirportTicketBookingSystem.UI.Extensions;

internal static class ProgramExtensions
{
    internal static void AddConfig(this IServiceCollection services)
    {
        services.AddSingleton<IMetadataService, MetadataService>();
        services.AddSingleton(typeof(IParser<>), typeof(CsvParser<>));
        services.AddSingleton<IBatchUploadService, BatchUploadService>();
        services.AddSingleton<IBookingService, BookingService>();
    }
}