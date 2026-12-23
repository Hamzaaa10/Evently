
namespace Evently.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    IEventRepository Events { get; }
    IVenueRepository Venues { get; }
    IBookingRepository Bookings { get; }
    IVenueSectionRepository VenueSections { get; }
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
