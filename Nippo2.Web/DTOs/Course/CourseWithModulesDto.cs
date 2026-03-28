namespace Nippo2.Web.DTOs.Course;

public sealed record CourseWithModulesDto(
    Guid Id,
    string Name,
    string Description,
    Guid AuthorId,
    bool IsActive,
    bool IsPublished,
    IReadOnlyCollection<LearningModuleWithLessonsDto> LearningModules,
    IReadOnlyCollection<TestModuleWithQuestionsDto> TestModules,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public sealed record LearningModuleWithLessonsDto(
    Guid Id,
    string Name,
    int ModuleOrderNumber,
    bool IsActive,
    IReadOnlyCollection<LessonDetailDto> Lessons
);

public sealed record LessonDetailDto(
    Guid Id,
    string Name,
    string Text,
    IReadOnlyCollection<string> ImageUrls,
    IReadOnlyCollection<string> VideoUrls,
    int OrderNumber
);

public sealed record TestModuleWithQuestionsDto(
    Guid Id,
    string Name,
    int ModuleOrderNumber,
    bool IsActive,
    int MaxAttempts,
    IReadOnlyCollection<QuestionDetailDto> Questions
);

public sealed record QuestionDetailDto(Guid Id, string QuestionText, int OrderNumber, bool IsOpenEnded = false);
