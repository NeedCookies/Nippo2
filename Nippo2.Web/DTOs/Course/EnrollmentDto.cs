namespace Nippo2.Web.DTOs.Course;

public sealed record EnrollmentResponse(
    Guid Id,
    Guid CourseId,
    string CourseName,
    DateTime EnrolledAt,
    int CompletedLessonsCount,
    int TotalLessonsCount,
    bool IsActive
);

public sealed record LessonProgressResponse(Guid Id, Guid LessonId, bool IsCompleted, DateTime? CompletedAt);

public sealed record CourseEnrollmentResponse(
    Guid Id,
    Guid UserId,
    string UserEmail,
    string UserFirstName,
    string UserLastName,
    DateTime EnrolledAt,
    int CompletedLessonsCount
);

public sealed record QuestionAnswerRequest(Guid QuestionId, string Answer);

public sealed record QuestionAnswerResponse(
    Guid AttemptId,
    Guid QuestionId,
    string UserAnswer,
    bool IsCorrect,
    int RemainingAttempts,
    bool IsOpenEnded
);
