using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp34.Migrations
{
    /// <inheritdoc />
    public partial class km : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rents_tapedvds_copyid",
                table: "rents");

            migrationBuilder.DropForeignKey(
                name: "FK_tapedvds_movie_movieid",
                table: "tapedvds");

            migrationBuilder.DropForeignKey(
                name: "FK_tapedvds_suppliers_subid",
                table: "tapedvds");

            migrationBuilder.AddForeignKey(
                name: "FK_rents_tapedvds_copyid",
                table: "rents",
                column: "copyid",
                principalTable: "tapedvds",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_tapedvds_movie_movieid",
                table: "tapedvds",
                column: "movieid",
                principalTable: "movie",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_tapedvds_suppliers_subid",
                table: "tapedvds",
                column: "subid",
                principalTable: "suppliers",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rents_tapedvds_copyid",
                table: "rents");

            migrationBuilder.DropForeignKey(
                name: "FK_tapedvds_movie_movieid",
                table: "tapedvds");

            migrationBuilder.DropForeignKey(
                name: "FK_tapedvds_suppliers_subid",
                table: "tapedvds");

            migrationBuilder.AddForeignKey(
                name: "FK_rents_tapedvds_copyid",
                table: "rents",
                column: "copyid",
                principalTable: "tapedvds",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tapedvds_movie_movieid",
                table: "tapedvds",
                column: "movieid",
                principalTable: "movie",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tapedvds_suppliers_subid",
                table: "tapedvds",
                column: "subid",
                principalTable: "suppliers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
