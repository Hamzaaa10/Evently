using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Evently.Infrastructure.Persistence.Configurations
{
    public class VenueSectionConfiguration : IEntityTypeConfiguration<VenueSection>
    {
        public void Configure(EntityTypeBuilder<VenueSection> builder)
        {
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(v => v.Capacity)
                .IsRequired();
            builder.HasOne(v => v.Venue).WithMany(v => v.Sections)
                .HasForeignKey(v => v.VenueId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_VenueSection_Capacity",
                    "[Capacity] > 0");
            });

        }
    }
}
