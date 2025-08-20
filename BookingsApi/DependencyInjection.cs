using BookingsApi.Interfaces.Repositories;
using BookingsApi.Interfaces.Services;
using BookingsApi.Models.Entities.Bookings;
using BookingsApi.Repositories;
using BookingsApi.Services;

namespace BookingsApi;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddSingleton<IListingRepository, ListingRepository>();
        services.AddSingleton<IVehicleRepository, VehicleRepository>();
        services.AddSingleton<IAccomodationBookingRepository, AccomodationBookingRepository>();
        services.AddSingleton<ITransportationBookingRepository, TransportationBookingRepository>();

        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IListingService, ListingService>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
