
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evently.Infrastructure.Persistence.Configurations;

public class BookingSeatConfiguration : IEntityTypeConfiguration<BookingSeat>
{
    public void Configure(EntityTypeBuilder<BookingSeat> builder)
    {
        builder.HasKey(bs => bs.Id);

        builder.HasOne(bs => bs.BookingItem)
            .WithMany(bi => bi.BookingSeats)
            .HasForeignKey(bs => bs.BookingItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bs => bs.EventSeat)
            .WithMany(es => es.BookingSeats)
            .HasForeignKey(bs => bs.EventSeatId)
            .OnDelete(DeleteBehavior.Restrict);

       
    }
}
