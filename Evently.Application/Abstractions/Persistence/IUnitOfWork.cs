
namespace Evently.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    IEventRepository Events { get; }
    IVenueRepository Venues { get; }
    IBookingRepository Bookings { get; }
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
