using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GradebookTracker.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddAcademicTerms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TermId",
                table: "GradeEntries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TermId",
                table: "AssessmentWeightings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AcademicTerms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicTerms", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AcademicTerms",
                columns: new[] { "Id", "EndDate", "IsActive", "Name", "StartDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Fall 2025", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "Spring 2026", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Fall 2026", new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GradeEntries_TermId",
                table: "GradeEntries",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentWeightings_TermId",
                table: "AssessmentWeightings",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssessmentWeightings_AcademicTerms_TermId",
                table: "AssessmentWeightings",
                column: "TermId",
                principalTable: "AcademicTerms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GradeEntries_AcademicTerms_TermId",
                table: "GradeEntries",
                column: "TermId",
                principalTable: "AcademicTerms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssessmentWeightings_AcademicTerms_TermId",
                table: "AssessmentWeightings");

            migrationBuilder.DropForeignKey(
                name: "FK_GradeEntries_AcademicTerms_TermId",
                table: "GradeEntries");

            migrationBuilder.DropTable(
                name: "AcademicTerms");

            migrationBuilder.DropIndex(
                name: "IX_GradeEntries_TermId",
                table: "GradeEntries");

            migrationBuilder.DropIndex(
                name: "IX_AssessmentWeightings_TermId",
                table: "AssessmentWeightings");

            migrationBuilder.DropColumn(
                name: "TermId",
                table: "GradeEntries");

            migrationBuilder.DropColumn(
                name: "TermId",
                table: "AssessmentWeightings");
        }
    }
}
