using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_EmployeeJobTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeJobTitleId",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeJobTitles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeJobTitles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeJobTitleId",
                table: "Employees",
                column: "EmployeeJobTitleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_EmployeeJobTitles_EmployeeJobTitleId",
                table: "Employees",
                column: "EmployeeJobTitleId",
                principalTable: "EmployeeJobTitles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_EmployeeJobTitles_EmployeeJobTitleId",
                table: "Employees");

            migrationBuilder.DropTable(
                name: "EmployeeJobTitles");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmployeeJobTitleId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmployeeJobTitleId",
                table: "Employees");
        }
    }
}
