using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReservationStateTimeStamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateCanceled",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateConfirmed",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDone",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateNotReached",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateProcessing",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReached",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReachedLate",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateWaiting",
                table: "Reservations",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateCanceled",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateConfirmed",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateDone",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateNotReached",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateProcessing",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateReached",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateReachedLate",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DateWaiting",
                table: "Reservations");
        }
    }
}
