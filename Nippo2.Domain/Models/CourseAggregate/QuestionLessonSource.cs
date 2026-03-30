namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Ссылка вопроса на уроки, на которых основывается данный вопрос.
/// </summary>
public class QuestionLessonSource : BaseEntity
{
    public QuestionLessonSource(Question question, Lesson lesson)
    {
        ArgumentNullException.ThrowIfNull(question);
        ArgumentNullException.ThrowIfNull(lesson);

        QuestionId = question.Id;
        Question = question;
        LessonId = lesson.Id;
        Lesson = lesson;
    }

    protected QuestionLessonSource()
        : base() { }

    public Guid QuestionId { get; private set; }

    public Question Question { get; private set; } = null!;

    public Guid LessonId { get; private set; }

    public Lesson Lesson { get; private set; } = null!;
}
