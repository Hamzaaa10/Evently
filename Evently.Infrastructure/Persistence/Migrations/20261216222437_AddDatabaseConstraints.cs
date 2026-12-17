using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evently.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261216222437_AddDatabaseConstraints : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddCheckConstraint(
            name: "CK_EventTicketType_Capacity",
            table: "EventTicketTypes",
            sql: "[Capacity] >= 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_EventTicketType_Inventory",
            table: "EventTicketTypes",
            sql: "[ReservedQuantity] >= 0 AND [SoldQuantity] >= 0 AND [ReservedQuantity] + [SoldQuantity] <= [Capacity]");

        migrationBuilder.AddCheckConstraint(
            name: "CK_EventTicketType_Price",
            table: "EventTicketTypes",
            sql: "[Price] >= 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_EventTicketType_Capacity",
            table: "EventTicketTypes");

        migrationBuilder.DropCheckConstraint(
            name: "CK_EventTicketType_Inventory",
            table: "EventTicketTypes");

        migrationBuilder.DropCheckConstraint(
            name: "CK_EventTicketType_Price",
            table: "EventTicketTypes");
    }
}
