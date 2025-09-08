using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp34.Migrations
{
    /// <inheritdoc />
    public partial class lol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "members",
                columns: table => new
                {
                    memberid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_members", x => x.memberid);
                });

            migrationBuilder.CreateTable(
                name: "movies",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    rating = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tapedvds",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    price = table.Column<double>(type: "float", nullable: false),
                    date = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    movieid = table.Column<int>(type: "int", nullable: false),
                    subid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tapedvds", x => x.id);
                    table.ForeignKey(
                        name: "FK_tapedvds_movies_movieid",
                        column: x => x.movieid,
                        principalTable: "movies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tapedvds_suppliers_subid",
                        column: x => x.subid,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rents",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rentdate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    returndate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    charge = table.Column<int>(type: "int", nullable: false),
                    memberid = table.Column<int>(type: "int", nullable: false),
                    copyid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rents", x => x.id);
                    table.ForeignKey(
                        name: "FK_rents_members_memberid",
                        column: x => x.memberid,
                        principalTable: "members",
                        principalColumn: "memberid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rents_tapedvds_copyid",
                        column: x => x.copyid,
                        principalTable: "tapedvds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_rents_copyid",
                table: "rents",
                column: "copyid");

            migrationBuilder.CreateIndex(
                name: "IX_rents_memberid",
                table: "rents",
                column: "memberid");

            migrationBuilder.CreateIndex(
                name: "IX_tapedvds_movieid",
                table: "tapedvds",
                column: "movieid");

            migrationBuilder.CreateIndex(
                name: "IX_tapedvds_subid",
                table: "tapedvds",
                column: "subid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rents");

            migrationBuilder.DropTable(
                name: "members");

            migrationBuilder.DropTable(
                name: "tapedvds");

            migrationBuilder.DropTable(
                name: "movies");

            migrationBuilder.DropTable(
                name: "suppliers");
        }
    }
}
