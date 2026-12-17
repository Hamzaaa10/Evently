using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Evently.Infrastructure.Persistence.Configurations
{
    public class SeatConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            builder.HasKey(v => v.Id);
            builder.Property(v => v.SeatNumber)
                .IsRequired()
                .HasMaxLength(10);
            builder.HasOne(v => v.VenueSection)
                .WithMany(vs => vs.Seats)
                .HasForeignKey(v => v.VenueSectionId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(v => v.EventSeats)
                .WithOne(es => es.Seat)
                .HasForeignKey(es => es.SeatId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(v => new { v.SeatNumber, v.VenueSectionId })
                .IsUnique();


        }
    }
}
