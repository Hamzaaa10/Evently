using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
    {
        public class BookingItem
        {
            public int Id { get; set; }

            public int Quantity { get; set; }

        //    public decimal UnitPrice { get; set; }

            // Booking Relationship
            public int BookingId { get; set; }
            public Booking Booking { get; set; } = null!;
        public ICollection<BookingSeat> BookingSeats { get; set; }
        = new List<BookingSeat>();
        public int EventTicketTypeId { get; set; }
        public EventTicketType EventTicketType { get; set; }
            = null!;
        public ICollection<Ticket> Tickets { get; set; }
         = new List<Ticket>();
    }
    }

