using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evently.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261216223500_AddBookingItemQuantityConstraint : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_BookingSeats_EventSeatId",
            table: "BookingSeats");

        migrationBuilder.AddCheckConstraint(
            name: "CK_VenueSection_Capacity",
            table: "VenueSections",
            sql: "[Capacity] > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Venue_Capacity",
            table: "Venues",
            sql: "[Capacity] > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Event_DateRange",
            table: "Events",
            sql: "[EndDate] > [StartDate]");

        migrationBuilder.CreateIndex(
            name: "IX_BookingSeats_EventSeatId",
            table: "BookingSeats",
            column: "EventSeatId");

        migrationBuilder.AddCheckConstraint(
            name: "CK_BookingItem_Quantity",
            table: "BookingItems",
            sql: "[Quantity] > 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_VenueSection_Capacity",
            table: "VenueSections");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Venue_Capacity",
            table: "Venues");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Event_DateRange",
            table: "Events");

        migrationBuilder.DropIndex(
            name: "IX_BookingSeats_EventSeatId",
            table: "BookingSeats");

        migrationBuilder.DropCheckConstraint(
            name: "CK_BookingItem_Quantity",
            table: "BookingItems");

        migrationBuilder.CreateIndex(
            name: "IX_BookingSeats_EventSeatId",
            table: "BookingSeats",
            column: "EventSeatId",
            unique: true);
    }
}
