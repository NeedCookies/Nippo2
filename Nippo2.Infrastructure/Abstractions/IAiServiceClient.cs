namespace Nippo2.Infrastructure.Abstractions;

public interface IAiServiceClient
{
    Task<AiGenerateQuestionsResponse> GenerateQuestionsAsync(AiGenerateQuestionsRequest request);
}

public record AiGenerateQuestionsRequest(
    string QuestionText,
    string StudentAnswer,
    List<AiLessonContent> LessonsContent,
    int Count,
    string Difficulty,
    string? SessionId = null
);

public record AiLessonContent(string LessonId, string Title, string Content);

public record AiGenerateQuestionsResponse(string SessionId, List<AiGeneratedQuestion> Questions);

public record AiGeneratedQuestion(string Text, List<string> ExpectedKeywords, string Difficulty, string FocusArea);
