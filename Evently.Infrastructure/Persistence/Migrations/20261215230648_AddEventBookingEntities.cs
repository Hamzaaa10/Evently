using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evently.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261215230648_AddEventBookingEntities : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Events_Venues_VenueId",
            table: "Events");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "VenueSections",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Venues",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Address",
            table: "Venues",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "SeatNumber",
            table: "Seats",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Events",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "Events",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.CreateTable(
            name: "Bookings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EventSeats",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EventId = table.Column<int>(type: "int", nullable: false),
                SeatId = table.Column<int>(type: "int", nullable: false),
                ReservedUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventSeats", x => x.Id);
                table.ForeignKey(
                    name: "FK_EventSeats_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EventSeats_Seats_SeatId",
                    column: x => x.SeatId,
                    principalTable: "Seats",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EventTicketTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                ReservedQuantity = table.Column<int>(type: "int", nullable: false),
                SoldQuantity = table.Column<int>(type: "int", nullable: false),
                EventId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventTicketTypes", x => x.Id);
                table.ForeignKey(
                    name: "FK_EventTicketTypes_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BookingItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Quantity = table.Column<int>(type: "int", nullable: false),
                BookingId = table.Column<int>(type: "int", nullable: false),
                EventTicketTypeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookingItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_BookingItems_Bookings_BookingId",
                    column: x => x.BookingId,
                    principalTable: "Bookings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_BookingItems_EventTicketTypes_EventTicketTypeId",
                    column: x => x.EventTicketTypeId,
                    principalTable: "EventTicketTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "BookingSeats",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BookingItemId = table.Column<int>(type: "int", nullable: false),
                EventSeatId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BookingSeats", x => x.Id);
                table.ForeignKey(
                    name: "FK_BookingSeats_BookingItems_BookingItemId",
                    column: x => x.BookingItemId,
                    principalTable: "BookingItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_BookingSeats_EventSeats_EventSeatId",
                    column: x => x.EventSeatId,
                    principalTable: "EventSeats",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Tickets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                QrCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                BookingItemId = table.Column<int>(type: "int", nullable: false),
                EventSeatId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tickets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tickets_BookingItems_BookingItemId",
                    column: x => x.BookingItemId,
                    principalTable: "BookingItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Tickets_EventSeats_EventSeatId",
                    column: x => x.EventSeatId,
                    principalTable: "EventSeats",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Venues_Id_Name",
            table: "Venues",
            columns: new[] { "Id", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Seats_SeatNumber_VenueSectionId",
            table: "Seats",
            columns: new[] { "SeatNumber", "VenueSectionId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_BookingItems_BookingId",
            table: "BookingItems",
            column: "BookingId");

        migrationBuilder.CreateIndex(
            name: "IX_BookingItems_EventTicketTypeId",
            table: "BookingItems",
            column: "EventTicketTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_BookingSeats_BookingItemId",
            table: "BookingSeats",
            column: "BookingItemId");

        migrationBuilder.CreateIndex(
            name: "IX_BookingSeats_EventSeatId",
            table: "BookingSeats",
            column: "EventSeatId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EventSeats_EventId_SeatId",
            table: "EventSeats",
            columns: new[] { "EventId", "SeatId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EventSeats_SeatId",
            table: "EventSeats",
            column: "SeatId");

        migrationBuilder.CreateIndex(
            name: "IX_EventTicketTypes_EventId",
            table: "EventTicketTypes",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_BookingItemId",
            table: "Tickets",
            column: "BookingItemId");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_EventSeatId",
            table: "Tickets",
            column: "EventSeatId");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_TicketNumber",
            table: "Tickets",
            column: "TicketNumber",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Events_Venues_VenueId",
            table: "Events",
            column: "VenueId",
            principalTable: "Venues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Events_Venues_VenueId",
            table: "Events");

        migrationBuilder.DropTable(
            name: "BookingSeats");

        migrationBuilder.DropTable(
            name: "Tickets");

        migrationBuilder.DropTable(
            name: "BookingItems");

        migrationBuilder.DropTable(
            name: "EventSeats");

        migrationBuilder.DropTable(
            name: "Bookings");

        migrationBuilder.DropTable(
            name: "EventTicketTypes");

        migrationBuilder.DropIndex(
            name: "IX_Venues_Id_Name",
            table: "Venues");

        migrationBuilder.DropIndex(
            name: "IX_Seats_SeatNumber_VenueSectionId",
            table: "Seats");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "VenueSections",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Venues",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Address",
            table: "Venues",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200);

        migrationBuilder.AlterColumn<string>(
            name: "SeatNumber",
            table: "Seats",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(10)",
            oldMaxLength: 10);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Events",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "Events",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(300)",
            oldMaxLength: 300);

        migrationBuilder.AddForeignKey(
            name: "FK_Events_Venues_VenueId",
            table: "Events",
            column: "VenueId",
            principalTable: "Venues",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
