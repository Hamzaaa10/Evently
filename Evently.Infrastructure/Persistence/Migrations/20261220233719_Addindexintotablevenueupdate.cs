using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evently.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261220233719_Addindexintotablevenueupdate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Venues_Id_Name",
            table: "Venues");

        migrationBuilder.CreateIndex(
            name: "IX_Venues_Name_Address",
            table: "Venues",
            columns: new[] { "Name", "Address" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Venues_Name_Address",
            table: "Venues");

        migrationBuilder.CreateIndex(
            name: "IX_Venues_Id_Name",
            table: "Venues",
            columns: new[] { "Id", "Name" },
            unique: true);
    }
}
