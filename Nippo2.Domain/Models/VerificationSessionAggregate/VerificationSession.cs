using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Domain.Models.VerificationSessionAggregate;

public enum VerificationSessionStatus
{
    Created = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3,
}

/// <summary>
/// Сессия тестирования ученика вопросами, генерируемыми LLM на основе ответов ученика для проверки его на усвоение самой темы.
/// </summary>
public class VerificationSession : BaseEntity
{
    public VerificationSession(Guid authorId, Guid questionAttemptId, int questionsCount, string difficulty)
    {
        if (questionsCount < 3 || questionsCount > 10)
            throw new ArgumentOutOfRangeException(nameof(questionsCount), "Количество вопросов должно быть от 3 до 10");

        AuthorId = authorId;
        QuestionAttemptId = questionAttemptId;
        QuestionsCount = questionsCount;
        Difficulty = difficulty.ToLowerInvariant();
        Status = VerificationSessionStatus.Created;
        GeneratedQuestions = [];
    }

    protected VerificationSession()
        : base() { }

    public Guid AuthorId { get; private set; }

    public Guid QuestionAttemptId { get; private set; }

    public int QuestionsCount { get; private set; }

    public string Difficulty { get; private set; } = "medium";

    public VerificationSessionStatus Status { get; private set; }

    public DateTime? StartedAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public List<GeneratedQuestion> GeneratedQuestions { get; private set; } = [];

    public void Start()
    {
        if (Status != VerificationSessionStatus.Created)
            throw new InvalidOperationException("Сессия уже начата или завершена");

        Status = VerificationSessionStatus.InProgress;
        StartedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != VerificationSessionStatus.InProgress)
            throw new InvalidOperationException("Сессия ещё не начата");

        Status = VerificationSessionStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == VerificationSessionStatus.Completed)
            throw new InvalidOperationException("Нельзя отменить завершённую сессию");

        Status = VerificationSessionStatus.Cancelled;
    }

    public void AddQuestions(IEnumerable<GeneratedQuestion> questions)
    {
        ArgumentNullException.ThrowIfNull(questions);

        foreach (var question in questions)
        {
            question.SetSessionId(Id);
            GeneratedQuestions.Add(question);
        }
    }
}
