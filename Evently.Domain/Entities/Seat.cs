using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class Seat
    {
        public int Id { get; set; }

        public string SeatNumber { get; set; } = string.Empty;

        // Foreign Key
        public int VenueSectionId { get; set; }

        // Navigation Property
        public ICollection<EventSeat> EventSeats { get; set; }
    = new List<EventSeat>();
        public VenueSection VenueSection { get; set; } = null!;
    }
}
