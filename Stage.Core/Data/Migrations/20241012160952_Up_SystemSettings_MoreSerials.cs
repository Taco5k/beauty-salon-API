using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_SystemSettings_MoreSerials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SerialLastCustomer",
                table: "SystemSettings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "SerialLastEmployee",
                table: "SystemSettings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "SerialLastReservation",
                table: "SystemSettings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SerialLastCustomer",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "SerialLastEmployee",
                table: "SystemSettings");

            migrationBuilder.DropColumn(
                name: "SerialLastReservation",
                table: "SystemSettings");
        }
    }
}
