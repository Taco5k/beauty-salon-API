using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Up_EmployeesGroup_EmployeesUp_EmployeesGroupItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "EmployeesGroups",
                type: "character varying(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeEmployeesGroup",
                columns: table => new
                {
                    EmployeesId = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEmployeesGroup", x => new { x.EmployeesId, x.GroupsId });
                    table.ForeignKey(
                        name: "FK_EmployeeEmployeesGroup_EmployeesGroups_GroupsId",
                        column: x => x.GroupsId,
                        principalTable: "EmployeesGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeEmployeesGroup_Employees_EmployeesId",
                        column: x => x.EmployeesId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeesGroupItem",
                columns: table => new
                {
                    EmployeesGroupsId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeesGroupItem", x => new { x.EmployeesGroupsId, x.ItemsId });
                    table.ForeignKey(
                        name: "FK_EmployeesGroupItem_EmployeesGroups_EmployeesGroupsId",
                        column: x => x.EmployeesGroupsId,
                        principalTable: "EmployeesGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeesGroupItem_Items_ItemsId",
                        column: x => x.ItemsId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeEmployeesGroup_GroupsId",
                table: "EmployeeEmployeesGroup",
                column: "GroupsId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeesGroupItem_ItemsId",
                table: "EmployeesGroupItem",
                column: "ItemsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeEmployeesGroup");

            migrationBuilder.DropTable(
                name: "EmployeesGroupItem");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "EmployeesGroups");
        }
    }
}
