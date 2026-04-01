using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnonForum.Migrations.Board
{
    /// <inheritdoc />
    public partial class dds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Boards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoardName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BoardDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BoardSymbols = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boards", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Boards",
                columns: new[] { "Id", "BoardDescription", "BoardName", "BoardSymbols" },
                values: new object[,]
                {
                    { 1, "Борд для простих повсякденних розмов", "Social", "soc" },
                    { 2, "Борд про технічні теми, все від заліза до штучного інтелекту", "Technical", "tech" },
                    { 3, "Борд про творчість, культуру та все пов'язане з ними", "Artist", "art" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Boards");
        }
    }
}
