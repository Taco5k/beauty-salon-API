using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_ReservationTag_ReservationsUp_Reservation_ReservationTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReservationReservationTag",
                columns: table => new
                {
                    ReservationsId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationReservationTag", x => new { x.ReservationsId, x.TagsId });
                    table.ForeignKey(
                        name: "FK_ReservationReservationTag_ReservationTags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "ReservationTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservationReservationTag_Reservations_ReservationsId",
                        column: x => x.ReservationsId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationReservationTag_TagsId",
                table: "ReservationReservationTag",
                column: "TagsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReservationReservationTag");
        }
    }
}
