using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_Cart_DateOfInvoiceUp_Cart_DateOfCompleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfCanceled",
                table: "Carts",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfCompleted",
                table: "Carts",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfInvoice",
                table: "Carts",
                type: "timestamp without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfCanceled",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "DateOfCompleted",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "DateOfInvoice",
                table: "Carts");
        }
    }
}
