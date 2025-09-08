using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp34.Migrations
{
    /// <inheritdoc />
    public partial class s : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rents_members_memberid",
                table: "rents");

            migrationBuilder.AddForeignKey(
                name: "FK_rents_members_memberid",
                table: "rents",
                column: "memberid",
                principalTable: "members",
                principalColumn: "memberid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rents_members_memberid",
                table: "rents");

            migrationBuilder.AddForeignKey(
                name: "FK_rents_members_memberid",
                table: "rents",
                column: "memberid",
                principalTable: "members",
                principalColumn: "memberid",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
