using System.Text.Json.Serialization;

namespace Nippo2.Infrastructure.Abstractions;

public interface IAiServiceClient
{
    Task<AiGenerateQuestionsResponse> GenerateQuestionsAsync(AiGenerateQuestionsRequest request);
}

public record AiGenerateQuestionsRequest(
    [property: JsonPropertyName("question_text")] string QuestionText,
    [property: JsonPropertyName("student_answer")] string StudentAnswer,
    [property: JsonPropertyName("lessons_content")] List<AiLessonContent> LessonsContent,
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("difficulty")] string Difficulty,
    [property: JsonPropertyName("session_id")] string? SessionId = null
);

public record AiLessonContent(
    [property: JsonPropertyName("lesson_id")] string LessonId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("content")] string Content
);

public record AiGenerateQuestionsResponse(
    [property: JsonPropertyName("session_id")] string SessionId,
    [property: JsonPropertyName("questions")] List<AiGeneratedQuestion> Questions
);

public record AiGeneratedQuestion(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("expected_keywords")] List<string> ExpectedKeywords,
    [property: JsonPropertyName("difficulty")] string Difficulty,
    [property: JsonPropertyName("focus_area")] string FocusArea
);
