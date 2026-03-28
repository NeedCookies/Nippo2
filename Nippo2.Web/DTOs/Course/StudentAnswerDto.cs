namespace Nippo2.Web.DTOs.Course;

public record StudentAnswerDto(
    Guid AttemptId,
    Guid EnrollmentId,
    string StudentName,
    string StudentEmail,
    string Answer,
    int? Grade,
    bool IsGraded,
    DateTime? GradedAt,
    DateTime SubmittedAt
);

public sealed record GradeAnswerRequest(int Grade);
