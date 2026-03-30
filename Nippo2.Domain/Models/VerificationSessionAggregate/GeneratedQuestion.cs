using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Domain.Models.VerificationSessionAggregate;

/// <summary>
/// Вопрос, сгенерированный LLM для сесси тестирования ученика.
/// </summary>
public class GeneratedQuestion : BaseEntity
{
    public GeneratedQuestion(string text, List<string> expectedKeywords, string difficulty, string focusArea)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentNullException.ThrowIfNull(expectedKeywords);

        Text = text;
        ExpectedKeywords = expectedKeywords;
        Difficulty = difficulty;
        FocusArea = focusArea;
        OrderNumber = 0;
    }

    protected GeneratedQuestion()
        : base() { }

    public Guid SessionId { get; private set; }

    public VerificationSession Session { get; private set; } = null!;

    public string Text { get; private set; } = null!;

    public List<string> ExpectedKeywords { get; private set; } = [];

    public string Difficulty { get; private set; } = "medium";

    public string FocusArea { get; private set; } = "теоретический";

    public int OrderNumber { get; private set; }

    public void SetSessionId(Guid sessionId)
    {
        SessionId = sessionId;
    }

    public void SetOrderNumber(int orderNumber)
    {
        OrderNumber = orderNumber;
    }
}
