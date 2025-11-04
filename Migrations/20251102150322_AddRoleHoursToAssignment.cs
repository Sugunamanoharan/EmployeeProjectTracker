using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeProjectManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleHoursToAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Hours",
                table: "Assignments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Assignments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hours",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Assignments");
        }
    }
}
