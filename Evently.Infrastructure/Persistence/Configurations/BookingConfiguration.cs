
using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evently.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.TotalPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.ExpiresAt)
            .IsRequired();

        builder.Property(b => b.Status)
            .IsRequired();

        builder.HasMany(b => b.BookingItems)
            .WithOne(bi => bi.Booking)
            .HasForeignKey(bi => bi.BookingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
