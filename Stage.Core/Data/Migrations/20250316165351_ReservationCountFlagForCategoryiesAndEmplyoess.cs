using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReservationCountFlagForCategoryiesAndEmplyoess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowInReservationsCountStats",
                table: "ItemCategories",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowInReservationsCountStats",
                table: "Employees",
                type: "boolean",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowInReservationsCountStats",
                table: "ItemCategories");

            migrationBuilder.DropColumn(
                name: "ShowInReservationsCountStats",
                table: "Employees");
        }
    }
}
