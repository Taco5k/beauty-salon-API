using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stage.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class Fix_Employee_EmployeeJobTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_EmployeeJobTitles_EmployeeJobTitleId",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "EmployeeJobTitleId",
                table: "Employees",
                newName: "JobTitleId");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_EmployeeJobTitleId",
                table: "Employees",
                newName: "IX_Employees_JobTitleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_EmployeeJobTitles_JobTitleId",
                table: "Employees",
                column: "JobTitleId",
                principalTable: "EmployeeJobTitles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_EmployeeJobTitles_JobTitleId",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "JobTitleId",
                table: "Employees",
                newName: "EmployeeJobTitleId");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_JobTitleId",
                table: "Employees",
                newName: "IX_Employees_EmployeeJobTitleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_EmployeeJobTitles_EmployeeJobTitleId",
                table: "Employees",
                column: "EmployeeJobTitleId",
                principalTable: "EmployeeJobTitles",
                principalColumn: "Id");
        }
    }
}
