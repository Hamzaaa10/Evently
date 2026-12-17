
using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using Evently.Infrastructure.Persistence;

namespace Evently.Infrastructure.Persistence.Repositories;

public class EventRepository
    : GenericRepository<Event>, IEventRepository
{
    public EventRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}
