namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Ссылка вопроса на уроки, на которых основывается данный вопрос.
/// </summary>
public class QuestionLessonSource : BaseEntity
{
    public QuestionLessonSource(Guid questionId, Guid lessonId)
    {
        QuestionId = questionId;
        LessonId = lessonId;
    }

    public QuestionLessonSource(Question question, Lesson lesson)
    {
        ArgumentNullException.ThrowIfNull(question);
        ArgumentNullException.ThrowIfNull(lesson);

        QuestionId = question.Id;
        Question = question;
        LessonId = lesson.Id;
        Lesson = lesson;
    }

    private QuestionLessonSource()
        : base() { }

    public Guid QuestionId { get; private set; }

    public Question? Question { get; private set; }

    public Guid LessonId { get; private set; }

    public Lesson? Lesson { get; private set; }
}
