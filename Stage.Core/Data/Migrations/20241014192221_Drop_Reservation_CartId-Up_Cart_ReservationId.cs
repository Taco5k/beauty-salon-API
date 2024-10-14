using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Drop_Reservation_CartIdUp_Cart_ReservationId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Carts_CartId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_CartId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CartId",
                table: "Reservations");

            migrationBuilder.AddColumn<Guid>(
                name: "ReservationId",
                table: "Carts",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_ReservationId",
                table: "Carts",
                column: "ReservationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Reservations_ReservationId",
                table: "Carts",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Reservations_ReservationId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_ReservationId",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "ReservationId",
                table: "Carts");

            migrationBuilder.AddColumn<Guid>(
                name: "CartId",
                table: "Reservations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CartId",
                table: "Reservations",
                column: "CartId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Carts_CartId",
                table: "Reservations",
                column: "CartId",
                principalTable: "Carts",
                principalColumn: "Id");
        }
    }
}
