using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnonForum.Migrations.Thread
{
    /// <inheritdoc />
    public partial class dd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ThreadsMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BoardOnId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThreadsMessages", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ThreadsMessages",
                columns: new[] { "Id", "BoardOnId", "CreatedOn", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Завжди було цікаво дізнатися у випадкових аноніммних пересічних як вони проводили свій день і що взагалі у них було цікавого", "Що було цікавого сьогодні?" },
                    { 2, 2, new DateTime(2026, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Тред, для оптимізаторів всіх процесів, вітаються поради про програмну оптимізацію, а не стандартна порада: \"іди купи собі ссд лол\"", "Як оптимізувати швидкість запуску ПК?" },
                    { 3, 3, new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Розкажіть випадковим людям, який ваш улюблений та незвичайний фільм можна було подивитися.", "Який фільм подивитися?" },
                    { 4, 1, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Розкажіть де б ви хотіли відпочити і чому рекомендували б туди поїхати на відпустку чи просто на вихідні", "Де відпочити?" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThreadsMessages");
        }
    }
}
