using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GradebookTracker.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddGradingConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "A_Threshold",
                table: "Subjects",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "B_Threshold",
                table: "Subjects",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "C_Threshold",
                table: "Subjects",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "D_Threshold",
                table: "Subjects",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PassThreshold",
                table: "Subjects",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AppliedWeightPercentage",
                table: "GradeEntries",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AssessmentWeightings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "AssessmentWeightings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "A_Threshold", "B_Threshold", "C_Threshold", "D_Threshold", "PassThreshold" },
                values: new object[] { 90m, 80m, 70m, 60m, 60m });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "A_Threshold", "B_Threshold", "C_Threshold", "D_Threshold", "PassThreshold" },
                values: new object[] { 90m, 80m, 70m, 60m, 60m });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "A_Threshold", "B_Threshold", "C_Threshold", "D_Threshold", "PassThreshold" },
                values: new object[] { 90m, 80m, 70m, 60m, 60m });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "A_Threshold", "B_Threshold", "C_Threshold", "D_Threshold", "PassThreshold" },
                values: new object[] { 90m, 80m, 70m, 60m, 60m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "A_Threshold",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "B_Threshold",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "C_Threshold",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "D_Threshold",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "PassThreshold",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "AppliedWeightPercentage",
                table: "GradeEntries");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AssessmentWeightings");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "AssessmentWeightings");
        }
    }
}
