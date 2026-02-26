namespace Nippo2.Application.DTOs.Course;

public sealed record CreateLearningModuleRequest(string Name);

public sealed record UpdateLearningModuleRequest(string? Name = null);

public sealed record LearningModuleDto(
    Guid Id,
    string Name,
    int Order,
    IReadOnlyCollection<LessonDto> Lessons
);
