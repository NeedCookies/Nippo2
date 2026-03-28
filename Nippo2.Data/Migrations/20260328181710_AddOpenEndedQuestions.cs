using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nippo2.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOpenEndedQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOpenEnded",
                table: "Questions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                table: "QuestionAttempts",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GradedAt",
                table: "QuestionAttempts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsGraded",
                table: "QuestionAttempts",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOpenEnded",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "QuestionAttempts");

            migrationBuilder.DropColumn(
                name: "GradedAt",
                table: "QuestionAttempts");

            migrationBuilder.DropColumn(
                name: "IsGraded",
                table: "QuestionAttempts");
        }
    }
}
