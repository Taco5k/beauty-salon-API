using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Drop_Reservation_BelongsTo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BelongsTo",
                table: "Reservations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BelongsTo",
                table: "Reservations",
                type: "integer",
                nullable: true);
        }
    }
}
