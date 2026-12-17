
using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;

namespace Evently.Infrastructure.Persistence.Repositories;

public class EventRepository
    : GenericRepository<Event>, IEventRepository
{
    public EventRepository(ApplicationDbContext context)
        : base(context)
    {
    }


}
