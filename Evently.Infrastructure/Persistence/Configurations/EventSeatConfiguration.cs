
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evently.Infrastructure.Persistence.Configurations;

public class EventSeatConfiguration : IEntityTypeConfiguration<EventSeat>
{
    public void Configure(EntityTypeBuilder<EventSeat> builder)
    {
        builder.HasKey(es => es.Id);

        // Event Relationship
        builder.HasOne(es => es.Event)
            .WithMany(e => e.EventSeats)
            .HasForeignKey(es => es.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seat Relationship
        builder.HasOne(es => es.Seat)
            .WithMany(s => s.EventSeats)
            .HasForeignKey(es => es.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prevent duplicate seats within the same event
        builder.HasIndex(es => new { es.EventId, es.SeatId })
            .IsUnique();
    }
}
