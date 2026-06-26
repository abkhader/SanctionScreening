using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SanctionScreening.Migrations
{
    /// <inheritdoc />
    public partial class LinkHistoryToClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningHistories_ClientId",
                table: "ScreeningHistories",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ScreeningHistories_Clients_ClientId",
                table: "ScreeningHistories",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScreeningHistories_Clients_ClientId",
                table: "ScreeningHistories");

            migrationBuilder.DropIndex(
                name: "IX_ScreeningHistories_ClientId",
                table: "ScreeningHistories");


        }
    }
}
