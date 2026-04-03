using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GradebookTracker.Backend.Migrations
{
    /// <inheritdoc />
    public partial class SeedSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "CreatedAt", "Name", "TeacherId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 20, 9, 4, 9, 448, DateTimeKind.Utc).AddTicks(7142), "Mathematics", 1 },
                    { 2, new DateTime(2026, 3, 20, 9, 4, 9, 448, DateTimeKind.Utc).AddTicks(7900), "Science", 1 },
                    { 3, new DateTime(2026, 3, 20, 9, 4, 9, 448, DateTimeKind.Utc).AddTicks(7903), "History", 1 },
                    { 4, new DateTime(2026, 3, 20, 9, 4, 9, 448, DateTimeKind.Utc).AddTicks(7905), "English Literature", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
