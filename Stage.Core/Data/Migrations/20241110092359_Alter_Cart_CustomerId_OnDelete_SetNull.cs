using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Alter_Cart_CustomerId_OnDelete_SetNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Reservations_ReservationId",
                table: "Carts");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Reservations_ReservationId",
                table: "Carts",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Reservations_ReservationId",
                table: "Carts");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Reservations_ReservationId",
                table: "Carts",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
