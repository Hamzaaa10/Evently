using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Evently.Infrastructure.Persistence.Repositories
{
    public class VenueRepository
    : GenericRepository<Venue>, IVenueRepository
    {
        public VenueRepository(ApplicationDbContext context)
            : base(context)
        {

        }
        public async Task<bool> ExistsByNameAndAddressAsync(
    string name,
    string address,
    CancellationToken cancellationToken = default,
    int? venueIdToExclude = null)
        {
            return await _context.Venues.AnyAsync(
                v => v.Name == name
                  && v.Address == address
                  && (!venueIdToExclude.HasValue || v.Id != venueIdToExclude.Value),
                cancellationToken);
        }
    }
}