using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nippo2.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAiCommentToQuestionAttempt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiComment",
                table: "QuestionAttempts",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiComment",
                table: "QuestionAttempts");
        }
    }
}
