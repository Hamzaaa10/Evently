using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Infrastructure.Persistence.Repositories
{
    public class VenueRepository
    : GenericRepository<Venue>, IVenueRepository
    {
        public VenueRepository(ApplicationDbContext context)
            : base(context)
        {
        }
    }
}