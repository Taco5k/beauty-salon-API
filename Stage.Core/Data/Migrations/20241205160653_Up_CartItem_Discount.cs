using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_CartItem_Discount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DiscountId",
                table: "CartItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_DiscountId",
                table: "CartItems",
                column: "DiscountId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_Discounts_DiscountId",
                table: "CartItems",
                column: "DiscountId",
                principalTable: "Discounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
        
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_Discounts_DiscountId",
                table: "CartItems");

            migrationBuilder.DropIndex(
                name: "IX_CartItems_DiscountId",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "DiscountId",
                table: "CartItems");
        }
    }
}