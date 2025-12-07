using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace emp.Migrations
{
    /// <inheritdoc />
    public partial class initialattempt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employeesss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    EmpName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Salary = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employeesss", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employeesss",
                columns: new[] { "Id", "EmpName", "Salary" },
                values: new object[,]
                {
                    { 1, "Arjun Kumar", 45000 },
                    { 2, "Sneha Ramesh", 52000 },
                    { 3, "David Thomas", 980000 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employeesss");
        }
    }
}
