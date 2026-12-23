using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Evently.Infrastructure.Persistence.Repositories
{
    public class VenueSectionRepository : GenericRepository<VenueSection>, IVenueSectionRepository
    {
        public VenueSectionRepository(ApplicationDbContext context)
            : base(context)
        {
        }
        public async Task<bool> ExistsByNameAsync(
    int venueId,
    string name,
    CancellationToken cancellationToken = default)
        {
            return await _context.VenueSections.AnyAsync(
                s => s.VenueId == venueId && s.Name == name,
                cancellationToken);
        }
    }
}
