using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserInCart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserWhoSetInovoicedId",
                table: "Carts",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserWhoSetInovoicedId",
                table: "Carts",
                column: "UserWhoSetInovoicedId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Users_UserWhoSetInovoicedId",
                table: "Carts",
                column: "UserWhoSetInovoicedId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Users_UserWhoSetInovoicedId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_UserWhoSetInovoicedId",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "UserWhoSetInovoicedId",
                table: "Carts");
        }
    }
}
