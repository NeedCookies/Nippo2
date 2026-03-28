namespace Nippo2.Web.DTOs.Course;

public record QuestionAttemptDto(
    Guid QuestionId,
    string LastAnswer,
    bool IsCorrect,
    int AttemptsCount,
    DateTime LastAttemptAt,
    int? Grade = null,
    bool IsGraded = false,
    DateTime? GradedAt = null
);
