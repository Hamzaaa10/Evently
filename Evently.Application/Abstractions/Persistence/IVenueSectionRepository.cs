using Evently.Domain.Entities;

namespace Evently.Application.Abstractions.Persistence
{
    public interface IVenueSectionRepository : IGenericRepository<VenueSection>
    {
        Task<bool> ExistsByNameAsync(
    int venueId,
    string name,
    CancellationToken cancellationToken = default);
    }
}
