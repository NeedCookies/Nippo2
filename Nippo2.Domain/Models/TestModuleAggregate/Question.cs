namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Represents question and right answer for it, which are set by the author.
/// </summary>
public class Question : BaseEntity
{
    public Question(string question, string rightAnswer, TestModule testModule)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question.Trim());
        ArgumentException.ThrowIfNullOrWhiteSpace(rightAnswer.Trim());

        QuestionText = question.Trim();
        RightAnswer = rightAnswer.Trim();

        TestModuleId = testModule.Id;
        TestModule = testModule;
    }

    protected Question()
        : base() { }

    public Guid TestModuleId { get; private set; }

    public TestModule TestModule { get; private set; } = null!;

    public string QuestionText { get; private set; } = null!;

    /// <summary>
    /// Right answer will be given by author of the course.
    /// </summary>
    public string RightAnswer { get; private set; } = null!;

    public int? OrderNumber => TestModule.GetItemOrderNumber(Id);

    public bool CheckAnswer(string answer)
    {
        return RightAnswer.ToLower() == answer.ToLower().Trim();
    }

    public void ChangeQuestionText(string newText)
    {
        if (string.IsNullOrWhiteSpace(newText))
            throw new ArgumentNullException(newText);
        if (newText == QuestionText)
            return;

        QuestionText = newText;
    }
}
