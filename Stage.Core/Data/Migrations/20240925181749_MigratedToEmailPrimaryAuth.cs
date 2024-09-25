using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class MigratedToEmailPrimaryAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Phone_PhoneCountryCode",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_PendingUsers_Phone_PhoneCountryCode",
                table: "PendingUsers");

            migrationBuilder.DropColumn(
                name: "PhoneCountryCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "PendingUsers");

            migrationBuilder.DropColumn(
                name: "PhoneCountryCode",
                table: "PendingUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhoneCountryCode",
                table: "Users",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "PendingUsers",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneCountryCode",
                table: "PendingUsers",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Phone_PhoneCountryCode",
                table: "Users",
                columns: new[] { "Phone", "PhoneCountryCode" },
                unique: true,
                filter: "\"Phone\" IS NOT NULL AND \"PhoneCountryCode\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PendingUsers_Phone_PhoneCountryCode",
                table: "PendingUsers",
                columns: new[] { "Phone", "PhoneCountryCode" },
                unique: true,
                filter: "\"Phone\" IS NOT NULL AND \"PhoneCountryCode\" IS NOT NULL");
        }
    }
}
