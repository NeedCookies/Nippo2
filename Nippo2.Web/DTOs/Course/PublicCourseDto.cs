namespace Nippo2.Application.DTOs.Course;

/// <summary>
/// Public course information available to anonymous users (catalog view).
/// </summary>
public sealed record PublicCourseDto(Guid Id, string Name, string Description, int ModulesCount, DateTime CreatedAt);

/// <summary>
/// Public learning module information available to anonymous users.
/// Contains only basic info without lesson content.
/// </summary>
public sealed record PublicLearningModuleDto(Guid Id, string Name, int Order, int LessonsCount);

/// <summary>
/// Public lesson preview available to anonymous users.
/// Contains only first 100 characters of text for preview.
/// </summary>
public sealed record PublicLessonPreviewDto(Guid Id, string Name, int? Order, string? PreviewText);

/// <summary>
/// Public test module information available to anonymous users.
/// Contains only basic info without questions.
/// </summary>
public sealed record PublicTestModuleDto(Guid Id, string Name, int Order, int MaxAttempts, int QuestionsCount);

/// <summary>
/// Public question preview available to anonymous users.
/// Contains only question text without the right answer.
/// </summary>
public sealed record PublicQuestionPreviewDto(Guid Id, string QuestionText, int? Order);
