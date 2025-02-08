using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_Reservation_DateOfExist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfExist",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfExist",
                table: "Reservations");
        }
    }
}
