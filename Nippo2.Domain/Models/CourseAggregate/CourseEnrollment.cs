using Nippo2.Domain.Models.User;

namespace Nippo2.Domain.Models.CourseAggregate;

public class CourseEnrollment : BaseEntity
{
    public CourseEnrollment(Guid userId, Guid courseId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId.ToString());
        ArgumentException.ThrowIfNullOrWhiteSpace(courseId.ToString());

        UserId = userId;
        CourseId = courseId;
        EnrolledAt = DateTime.UtcNow;
    }

    protected CourseEnrollment()
        : base() { }

    public Guid UserId { get; private set; }

    public Guid CourseId { get; private set; }

    public DateTime EnrolledAt { get; private set; }

    public Course Course { get; private set; } = null!;

    public AppUser User { get; private set; } = null!;

    public IReadOnlyCollection<LessonProgress> LessonProgress => _lessonProgress.ToList();

    private List<LessonProgress> _lessonProgress { get; set; } = [];

    public int GetCompletedLessonsCount() => _lessonProgress.Count(lp => lp.IsCompleted);

    public void Unenroll()
    {
        Remove();
    }

    public void Reactivate()
    {
        Restore();
    }
}
