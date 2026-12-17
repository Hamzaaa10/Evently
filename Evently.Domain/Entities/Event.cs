using Evently.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class Event
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
        public EventStatus Status { get; set; } = EventStatus.Draft;
        public EventType Type { get; set; }
        public int VenueId { get; set; }
        public int OrganizerId { get; set; }
        public Venue Venue { get; set; } = null!;
        public ICollection<EventTicketType> TicketTypes { get; set; }
    = new List<EventTicketType>();
        public ICollection<EventSeat> EventSeats { get; set; }
    = new List<EventSeat>();


    }
}
