using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_ReservationLog_FullLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateEnd",
                table: "ReservationLogs",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateStart",
                table: "ReservationLogs",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "ReservationLogs",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsWedding",
                table: "ReservationLogs",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "Notes",
                table: "ReservationLogs",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Referral",
                table: "ReservationLogs",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReservationLogs_EmployeeId",
                table: "ReservationLogs",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationLogs_Employees_EmployeeId",
                table: "ReservationLogs",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReservationLogs_Employees_EmployeeId",
                table: "ReservationLogs");

            migrationBuilder.DropIndex(
                name: "IX_ReservationLogs_EmployeeId",
                table: "ReservationLogs");

            migrationBuilder.DropColumn(
                name: "DateEnd",
                table: "ReservationLogs");

            migrationBuilder.DropColumn(
                name: "DateStart",
                table: "ReservationLogs");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "ReservationLogs");

            migrationBuilder.DropColumn(
                name: "IsWedding",
                table: "ReservationLogs");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ReservationLogs");

            migrationBuilder.DropColumn(
                name: "Referral",
                table: "ReservationLogs");
        }
    }
}
