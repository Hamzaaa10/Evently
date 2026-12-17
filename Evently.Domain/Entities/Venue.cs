using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class Venue
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public int Capacity { get; set; }
        public ICollection<VenueSection> Sections { get; set; }
        = new List<VenueSection>();
        public ICollection<Event> Events { get; set; }
    = new List<Event>();
    }
}
