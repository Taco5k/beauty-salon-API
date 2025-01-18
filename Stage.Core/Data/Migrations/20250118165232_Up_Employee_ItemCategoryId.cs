using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_Employee_ItemCategoryId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ItemCategoryId",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ItemCategoryId",
                table: "Employees",
                column: "ItemCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_ItemCategories_ItemCategoryId",
                table: "Employees",
                column: "ItemCategoryId",
                principalTable: "ItemCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_ItemCategories_ItemCategoryId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_ItemCategoryId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ItemCategoryId",
                table: "Employees");
        }
    }
}
