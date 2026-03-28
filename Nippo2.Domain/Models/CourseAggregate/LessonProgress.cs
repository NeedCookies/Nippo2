namespace Nippo2.Domain.Models.CourseAggregate;

public class LessonProgress : BaseEntity
{
    public LessonProgress(Guid enrollmentId, Guid lessonId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(enrollmentId.ToString());
        ArgumentException.ThrowIfNullOrWhiteSpace(lessonId.ToString());

        EnrollmentId = enrollmentId;
        LessonId = lessonId;
        IsCompleted = false;
        CompletedAt = null;
    }

    protected LessonProgress()
        : base() { }

    public Guid EnrollmentId { get; private set; }

    public Guid LessonId { get; private set; }

    public bool IsCompleted { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public CourseEnrollment Enrollment { get; private set; } = null!;

    public Lesson Lesson { get; private set; } = null!;

    public void MarkCompleted()
    {
        if (IsCompleted)
            return;

        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
    }
}
