using Evently.Application.Abstractions.Persistence;

namespace Evently.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IEventRepository Events { get; }
    public IVenueRepository Venues { get; }
    public IBookingRepository Bookings { get; }

    public IVenueSectionRepository VenueSections { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IEventRepository events,
        IVenueRepository venues,
        IVenueSectionRepository venueSections,
        IBookingRepository bookings)
    {
        _context = context;
        Events = events;
        Venues = venues;
        VenueSections = venueSections;
        Bookings = bookings;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}