
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evently.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.TicketNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(t => t.TicketNumber)
            .IsUnique();

        builder.Property(t => t.QrCode)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.Status)
            .IsRequired();

        builder.HasOne(t => t.BookingItem)
            .WithMany(bi => bi.Tickets)
            .HasForeignKey(t => t.BookingItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.EventSeat)
            .WithMany(es => es.Tickets)
            .HasForeignKey(t => t.EventSeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
