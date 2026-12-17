
using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;

namespace Evently.Infrastructure.Persistence.Repositories;

public class BookingRepository
    : GenericRepository<Booking>, IBookingRepository
{
    public BookingRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}
