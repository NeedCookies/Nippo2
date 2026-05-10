namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Ответ ученика на вопрос с открытым ответом.
/// Может содержать также оценку преподавателя.
/// </summary>
public class QuestionAttempt : BaseEntity
{
    public QuestionAttempt(Guid enrollmentId, Guid questionId, string answer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(answer.Trim());

        EnrollmentId = enrollmentId;
        QuestionId = questionId;
        Answer = answer.Trim();
        IsCorrect = false;
        IsGraded = false;
    }

    protected QuestionAttempt()
        : base() { }

    public Guid EnrollmentId { get; private set; }

    public Guid QuestionId { get; private set; }

    public string Answer { get; private set; } = null!;

    public bool IsCorrect { get; private set; }

    public int? Grade { get; private set; }

    public string? AiComment { get; private set; }

    public bool IsGraded { get; private set; }

    public DateTime? GradedAt { get; private set; }

    public bool IsPassed => Grade >= 3; // Если оценка выше трех, считаем что ученик прошел данный вопрос

    public CourseEnrollment Enrollment { get; private set; } = null!;

    public Question Question { get; private set; } = null!;

    public void MarkCorrect()
    {
        IsCorrect = true;
    }

    public void GradeAnswer(int grade)
    {
        if (grade < 1 || grade > 5)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оценка должна быть от 1 до 5");

        Grade = grade;
        IsGraded = true;
        GradedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Сохраняет критериальную оценку от AI.
    /// Итоговую оценку (Grade) выставляет ТОЛЬКО преподаватель.
    /// </summary>
    public void SaveAiCriteria(string? criteriaJson)
    {
        AiComment = criteriaJson;
        IsGraded = false; // Оценка преподавателем еще не выставлена
        GradedAt = null;
    }
}
