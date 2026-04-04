namespace Nippo2.Web.DTOs.Verification;

public sealed record CreateVerificationSessionRequest(Guid AttemptId, int QuestionsCount, string Difficulty);

public record VerificationSessionDto(
    Guid Id,
    Guid AttemptId,
    int QuestionsCount,
    string Difficulty,
    string Status,
    DateTime CreatedAt,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    List<GeneratedQuestionDto> Questions
);

public record GeneratedQuestionDto(
    Guid Id,
    string Text,
    List<string> ExpectedKeywords,
    string Difficulty,
    string FocusArea,
    int OrderNumber
);

public sealed record StartVerificationSessionRequest();

public sealed record CompleteVerificationSessionRequest();

public sealed record RegenerateQuestionsRequest(int? QuestionsCount = null, string? Difficulty = null);
