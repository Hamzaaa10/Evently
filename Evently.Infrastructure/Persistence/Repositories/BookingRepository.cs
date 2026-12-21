using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Evently.Infrastructure.Persistence.Repositories;

public class BookingRepository
    : GenericRepository<Booking>, IBookingRepository
{
    public BookingRepository(ApplicationDbContext context)
        : base(context)
    {

    }
    public async Task<bool> HasBookingsAsync(
    int eventId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .AnyAsync(
                b => b.BookingItems.Any(
                    bi => bi.EventTicketType.EventId == eventId),
                cancellationToken);
    }
}
