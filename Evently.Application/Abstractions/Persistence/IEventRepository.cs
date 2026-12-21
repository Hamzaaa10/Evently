using Evently.Domain.Entities;

namespace Evently.Application.Abstractions.Persistence
{
    public interface IEventRepository : IGenericRepository<Event>
    {
        Task<bool> HasBookingsAsync(
   int eventId,
   CancellationToken cancellationToken = default);
    }
}
