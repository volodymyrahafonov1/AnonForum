using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnonForum.Migrations
{
    /// <inheritdoc />
    public partial class sad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    createdOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThreadOnId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Messages",
                columns: new[] { "Id", "MessageText", "ThreadOnId", "createdOn" },
                values: new object[,]
                {
                    { 1, "Повідомлення", 1, new DateTime(2026, 12, 25, 12, 20, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Повідомлення", 2, new DateTime(2026, 12, 25, 12, 22, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Повідомлення", 3, new DateTime(2026, 12, 25, 12, 22, 30, 0, DateTimeKind.Unspecified) },
                    { 4, "Повідомлення", 4, new DateTime(2026, 12, 25, 12, 23, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages");
        }
    }
}
