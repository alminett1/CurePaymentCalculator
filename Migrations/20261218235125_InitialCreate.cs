using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CurePaymentCalculator.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CureCases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EmployeeName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Classification = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    RequiredRate = table.Column<decimal>(type: "TEXT", nullable: false),
                    PaidRate = table.Column<decimal>(type: "TEXT", nullable: false),
                    HoursWorked = table.Column<decimal>(type: "TEXT", nullable: false),
                    Payday = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CurePaymentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ImageFileName = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CureCases", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CureCases");
        }
    }
}
