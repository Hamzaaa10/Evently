using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Domain.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }

        public BookingStatus Status { get; set; }

        public ICollection<BookingItem> BookingItems { get; set; }
            = new List<BookingItem>();
    }
}
