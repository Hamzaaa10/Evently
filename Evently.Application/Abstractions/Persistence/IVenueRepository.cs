using Evently.Domain.Entities;

namespace Evently.Application.Abstractions.Persistence
{

    public interface IVenueRepository : IGenericRepository<Venue>
    {
        Task<bool> ExistsByNameAndAddressAsync(
    string name,
    string address,
    CancellationToken cancellationToken = default,
    int? venueIdToExclude = null);
    }
}
