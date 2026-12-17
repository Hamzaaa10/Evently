using Evently.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evently.Infrastructure.Persistence.Configurations;

public class EventTicketTypeConfiguration
    : IEntityTypeConfiguration<EventTicketType>
{
    public void Configure(EntityTypeBuilder<EventTicketType> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(t => t.Capacity)
            .IsRequired();

        builder.Property(t => t.ReservedQuantity)
            .IsRequired();

        builder.Property(t => t.SoldQuantity)
            .IsRequired();

        builder.HasOne(t => t.Event)
            .WithMany(e => e.TicketTypes)
            .HasForeignKey(t => t.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_EventTicketType_Price",
                "[Price] >= 0");

            table.HasCheckConstraint(
                "CK_EventTicketType_Capacity",
                "[Capacity] >= 0");

            table.HasCheckConstraint(
                "CK_EventTicketType_Inventory",
                "[ReservedQuantity] >= 0 AND [SoldQuantity] >= 0 AND [ReservedQuantity] + [SoldQuantity] <= [Capacity]");
        });
    }
}