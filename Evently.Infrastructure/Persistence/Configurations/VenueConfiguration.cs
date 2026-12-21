using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Evently.Infrastructure.Persistence.Configurations
{
    public class VenueConfiguration : IEntityTypeConfiguration<Venue>
    {
        public void Configure(EntityTypeBuilder<Venue> builder)
        {
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(v => v.Address)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(v => v.Capacity)
                .IsRequired();
            builder.HasMany(v => v.Sections)
                .WithOne(s => s.Venue)
                .HasForeignKey(s => s.VenueId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(v => new { v.Name, v.Address })
                   .IsUnique();
            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Venue_Capacity",
                    "[Capacity] > 0");
            });
        }
    }
}
