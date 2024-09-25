using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class kljfsdklfs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Notifications_NotificationId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_NotificationId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NotificationId",
                table: "Users");

            migrationBuilder.CreateTable(
                name: "UserNotification",
                columns: table => new
                {
                    NotificationsReceivedId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotifiersId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserNotification", x => new { x.NotificationsReceivedId, x.NotifiersId });
                    table.ForeignKey(
                        name: "FK_UserNotification_Notifications_NotificationsReceivedId",
                        column: x => x.NotificationsReceivedId,
                        principalTable: "Notifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserNotification_Users_NotifiersId",
                        column: x => x.NotifiersId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserNotification_NotifiersId",
                table: "UserNotification",
                column: "NotifiersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserNotification");

            migrationBuilder.AddColumn<Guid>(
                name: "NotificationId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_NotificationId",
                table: "Users",
                column: "NotificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Notifications_NotificationId",
                table: "Users",
                column: "NotificationId",
                principalTable: "Notifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
