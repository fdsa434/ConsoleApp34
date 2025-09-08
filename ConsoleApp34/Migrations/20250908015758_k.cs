using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp34.Migrations
{
    /// <inheritdoc />
    public partial class k : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rents_members_memberid",
                table: "rents");

            migrationBuilder.DropForeignKey(
                name: "FK_tapedvds_movies_movieid",
                table: "tapedvds");

            migrationBuilder.DropPrimaryKey(
                name: "PK_movies",
                table: "movies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_members",
                table: "members");

            migrationBuilder.RenameTable(
                name: "movies",
                newName: "movie");

            migrationBuilder.RenameTable(
                name: "members",
                newName: "member");

            migrationBuilder.AlterColumn<int>(
                name: "memberid",
                table: "rents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_movie",
                table: "movie",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_member",
                table: "member",
                column: "memberid");

            migrationBuilder.AddForeignKey(
                name: "FK_rents_member_memberid",
                table: "rents",
                column: "memberid",
                principalTable: "member",
                principalColumn: "memberid");

            migrationBuilder.AddForeignKey(
                name: "FK_tapedvds_movie_movieid",
                table: "tapedvds",
                column: "movieid",
                principalTable: "movie",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rents_member_memberid",
                table: "rents");

            migrationBuilder.DropForeignKey(
                name: "FK_tapedvds_movie_movieid",
                table: "tapedvds");

            migrationBuilder.DropPrimaryKey(
                name: "PK_movie",
                table: "movie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_member",
                table: "member");

            migrationBuilder.RenameTable(
                name: "movie",
                newName: "movies");

            migrationBuilder.RenameTable(
                name: "member",
                newName: "members");

            migrationBuilder.AlterColumn<int>(
                name: "memberid",
                table: "rents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_movies",
                table: "movies",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_members",
                table: "members",
                column: "memberid");

            migrationBuilder.AddForeignKey(
                name: "FK_rents_members_memberid",
                table: "rents",
                column: "memberid",
                principalTable: "members",
                principalColumn: "memberid");

            migrationBuilder.AddForeignKey(
                name: "FK_tapedvds_movies_movieid",
                table: "tapedvds",
                column: "movieid",
                principalTable: "movies",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
