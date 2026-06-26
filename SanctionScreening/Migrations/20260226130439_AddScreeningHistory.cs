using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SanctionScreening.Migrations
{
    /// <inheritdoc />
    public partial class AddScreeningHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScreeningHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestDateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestNationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MatchScore = table.Column<double>(type: "float", nullable: false),
                    IsMatch = table.Column<bool>(type: "bit", nullable: false),
                    MatchedSanctionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningHistories", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScreeningHistories");
        }
    }
}
