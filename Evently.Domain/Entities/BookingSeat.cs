using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class BookingSeat
    {
        public int Id { get; set; }

        public int BookingItemId { get; set; }
        public BookingItem BookingItem { get; set; } = null!;

        public int EventSeatId { get; set; }
        public EventSeat EventSeat { get; set; } = null!;
    }
}
