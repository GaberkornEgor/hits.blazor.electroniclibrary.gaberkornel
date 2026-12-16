using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hits.blazor.electroniclibrary.gaberkornel.Migrations
{
    /// <inheritdoc />
    public partial class AddFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Loans",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "RequsteredAt",
                table: "LibraryUsers",
                newName: "RegisteredAt");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 1, "Роман-эпопея", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 1, "Роман", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 2, "Роман в стихах", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 2, "Пьеса", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 2, "Поэма", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 2, "Роман", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 2, "Роман", 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 2, "Исторический роман", 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RegisteredAt",
                table: "LibraryUsers",
                newName: "RequsteredAt");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AvailableCopies", "Genre", "TotalCopies" },
                values: new object[] { 0, "", 1 });

            migrationBuilder.InsertData(
                table: "Loans",
                columns: new[] { "Id", "BookId", "DueDate", "IssuedAt", "LibraryUserId", "ReturnedAt" },
                values: new object[] { 3, 3, new DateTime(2026, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null });
        }
    }
}
