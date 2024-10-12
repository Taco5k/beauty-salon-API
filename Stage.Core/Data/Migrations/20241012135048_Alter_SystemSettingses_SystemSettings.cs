using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Alter_SystemSettingses_SystemSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemSettingses",
                table: "SystemSettingses");

            migrationBuilder.RenameTable(
                name: "SystemSettingses",
                newName: "SystemSettings");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemSettings",
                table: "SystemSettings",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SystemSettings",
                table: "SystemSettings");

            migrationBuilder.RenameTable(
                name: "SystemSettings",
                newName: "SystemSettingses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SystemSettingses",
                table: "SystemSettingses",
                column: "Id");
        }
    }
}
