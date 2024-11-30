using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_CustomerWalletLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomerWalletId",
                table: "CustomerWallets",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CustomerWalletLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WalletId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    CartId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Action = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerWalletLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerWalletLogs_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CustomerWalletLogs_CustomerWallets_WalletId",
                        column: x => x.WalletId,
                        principalTable: "CustomerWallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CustomerWalletLogs_Users_ActorId",
                        column: x => x.ActorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerWallets_CustomerWalletId",
                table: "CustomerWallets",
                column: "CustomerWalletId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerWalletLogs_ActorId",
                table: "CustomerWalletLogs",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerWalletLogs_CartId",
                table: "CustomerWalletLogs",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerWalletLogs_WalletId",
                table: "CustomerWalletLogs",
                column: "WalletId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerWallets_CustomerWallets_CustomerWalletId",
                table: "CustomerWallets",
                column: "CustomerWalletId",
                principalTable: "CustomerWallets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerWallets_CustomerWallets_CustomerWalletId",
                table: "CustomerWallets");

            migrationBuilder.DropTable(
                name: "CustomerWalletLogs");

            migrationBuilder.DropIndex(
                name: "IX_CustomerWallets_CustomerWalletId",
                table: "CustomerWallets");

            migrationBuilder.DropColumn(
                name: "CustomerWalletId",
                table: "CustomerWallets");
        }
    }
}
