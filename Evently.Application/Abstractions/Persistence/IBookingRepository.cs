using Evently.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Application.Abstractions.Persistence
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
    }
}
