using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class EventSeat
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public int SeatId { get; set; }
        public Seat Seat { get; set; } = null!;
        public DateTime? ReservedUntil { get; set; }
        public ICollection<BookingSeat> BookingSeats { get; set; }
    = new List<BookingSeat>();
        public ICollection<Ticket> Tickets { get; set; }
     = new List<Ticket>();
        public EventSeatStatus Status { get; set; } = EventSeatStatus.Available;
    }
}
