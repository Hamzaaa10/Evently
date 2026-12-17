using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class Ticket
    {
        
    public int Id { get; set; }

        public string TicketNumber { get; set; } = string.Empty;

        public string QrCode { get; set; } = string.Empty;

        public TicketStatus Status { get; set; } = TicketStatus.Valid;

        // BookingItem Relationship
        public int BookingItemId { get; set; }
        public BookingItem BookingItem { get; set; } = null!;

        // Reserved Seating (Optional)
        public int? EventSeatId { get; set; }
        public EventSeat? EventSeat { get; set; }
    
}
}
