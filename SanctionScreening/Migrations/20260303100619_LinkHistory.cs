using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SanctionScreening.Migrations
{
    /// <inheritdoc />
    public partial class LinkHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScreeningHistories_Clients_ClientId",
                table: "ScreeningHistories");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "ScreeningHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ScreeningHistories_Clients_ClientId",
                table: "ScreeningHistories",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScreeningHistories_Clients_ClientId",
                table: "ScreeningHistories");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "ScreeningHistories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ScreeningHistories_Clients_ClientId",
                table: "ScreeningHistories",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
