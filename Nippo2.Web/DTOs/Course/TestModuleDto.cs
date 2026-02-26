namespace Nippo2.Application.DTOs.Course;

public sealed record CreateTestModuleRequest(string Name, int MaxAttempts = 3);

public sealed record UpdateTestModuleRequest(string? Name = null, int? MaxAttempts = null);

public sealed record TestModuleDto(
    Guid Id,
    string Name,
    int Order,
    int MaxAttempts,
    IReadOnlyCollection<QuestionDto> Questions
);

public sealed record QuestionDto(Guid Id, string QuestionText, int? Order);

public sealed record CreateQuestionRequest(string QuestionText, string RightAnswer);

public sealed record UpdateQuestionRequest(string? QuestionText = null, string? RightAnswer = null);
