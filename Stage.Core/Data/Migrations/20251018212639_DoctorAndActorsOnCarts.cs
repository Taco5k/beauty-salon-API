using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class DoctorAndActorsOnCarts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Users_UserWhoSetInovoicedId",
                table: "Carts");

            migrationBuilder.CreateTable(
                name: "UserModifiedCarts",
                columns: table => new
                {
                    CartsItemsModifiedId = table.Column<Guid>(type: "uuid", nullable: false),
                    UsersWhoModifiedItemsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserModifiedCarts", x => new { x.CartsItemsModifiedId, x.UsersWhoModifiedItemsId });
                    table.ForeignKey(
                        name: "FK_UserModifiedCarts_Carts_CartsItemsModifiedId",
                        column: x => x.CartsItemsModifiedId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserModifiedCarts_Users_UsersWhoModifiedItemsId",
                        column: x => x.UsersWhoModifiedItemsId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserModifiedCarts_UsersWhoModifiedItemsId",
                table: "UserModifiedCarts",
                column: "UsersWhoModifiedItemsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Users_UserWhoSetInovoicedId",
                table: "Carts",
                column: "UserWhoSetInovoicedId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Users_UserWhoSetInovoicedId",
                table: "Carts");

            migrationBuilder.DropTable(
                name: "UserModifiedCarts");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Users_UserWhoSetInovoicedId",
                table: "Carts",
                column: "UserWhoSetInovoicedId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
