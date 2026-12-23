
using Evently.Application.Abstractions.Persistence;
using Evently.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Evently.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IVenueRepository, VenueRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IVenueSectionRepository, VenueSectionRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
