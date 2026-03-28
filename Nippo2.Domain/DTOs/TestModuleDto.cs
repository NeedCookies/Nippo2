namespace Nippo2.Domain.DTOs.Course;

public sealed record CreateTestModuleRequest(string Name, int MaxAttempts = 3);

public sealed record UpdateTestModuleRequest(string? Name = null, int? MaxAttempts = null);

public sealed record TestModuleDto(
    Guid Id,
    string Name,
    int Order,
    int MaxAttempts,
    IReadOnlyCollection<QuestionDto> Questions
);

public sealed record QuestionDto(
    Guid Id,
    string QuestionText,
    int? Order,
    string? RightAnswer = null,
    bool IsOpenEnded = false
);

public sealed record CreateQuestionRequest(string QuestionText, string? RightAnswer = null, bool IsOpenEnded = false);

public sealed record UpdateQuestionRequest(
    Guid QuestionId,
    string? QuestionText = null,
    string? RightAnswer = null,
    bool? IsOpenEnded = null
);
