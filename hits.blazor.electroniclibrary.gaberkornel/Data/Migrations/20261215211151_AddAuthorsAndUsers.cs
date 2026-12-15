using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace hits.blazor.electroniclibrary.gaberkornel.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthorsAndUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthYear = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LibraryUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequsteredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibraryUsers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "BirthYear", "FullName" },
                values: new object[,]
                {
                    { 1, 1828, "Лев Толстой" },
                    { 2, 1821, "Фёдор Достоевский" },
                    { 3, 1799, "Александр Пушкин" },
                    { 4, 1860, "Антон Чехов" },
                    { 5, 1809, "Николай Гоголь" }
                });

            migrationBuilder.InsertData(
                table: "LibraryUsers",
                columns: new[] { "Id", "Email", "FullName", "Phone", "RequsteredAt" },
                values: new object[,]
                {
                    { 1, "ivanov@example.com", "Иван Иванов Иванович", "1234567890", new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "petrov@example.com", "Петр Петров Петрович", "0987654321", new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "sidorov@example.com", "Сидоров Сидор Сидорович", "1112223333", new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "LibraryUsers");
        }
    }
}
