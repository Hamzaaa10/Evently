using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class VenueSection
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Capacity { get; set; }

        // Foreign Key
        public int VenueId { get; set; }

        // Navigation Property
        public Venue Venue { get; set; } = null!;
        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}
