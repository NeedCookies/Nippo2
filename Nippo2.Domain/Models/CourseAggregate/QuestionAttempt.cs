namespace Nippo2.Domain.Models.CourseAggregate;

public class QuestionAttempt : BaseEntity
{
    public QuestionAttempt(Guid enrollmentId, Guid questionId, string answer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(answer.Trim());

        EnrollmentId = enrollmentId;
        QuestionId = questionId;
        Answer = answer.Trim();
        IsCorrect = false;
    }

    protected QuestionAttempt()
        : base() { }

    public Guid EnrollmentId { get; private set; }

    public Guid QuestionId { get; private set; }

    public string Answer { get; private set; } = null!;

    public bool IsCorrect { get; private set; }

    public CourseEnrollment Enrollment { get; private set; } = null!;

    public Question Question { get; private set; } = null!;

    public void MarkCorrect()
    {
        IsCorrect = true;
    }
}
