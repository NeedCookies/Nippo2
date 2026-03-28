using Nippo2.Domain.DTOs.Course;

namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Represents question and right answer for it, which are set by the author.
/// </summary>
public class Question : BaseEntity
{
    public Question(string question, string rightAnswer, TestModule testModule, bool isOpenEnded = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question.Trim());

        if (!isOpenEnded)
            ArgumentException.ThrowIfNullOrWhiteSpace(rightAnswer.Trim());

        QuestionText = question.Trim();
        RightAnswer = rightAnswer?.Trim() ?? string.Empty;
        IsOpenEnded = isOpenEnded;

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

    public bool IsOpenEnded { get; private set; }

    public int? OrderNumber => TestModule.GetItemOrderNumber(Id);

    public bool CheckAnswer(string answer)
    {
        return RightAnswer.ToLower() == answer.ToLower().Trim();
    }

    public Question UpdateInfo(UpdateQuestionRequest request)
    {
        ChangeQuestionText(request.QuestionText);
        ChangeRightAnswer(request.RightAnswer);
        if (request.IsOpenEnded.HasValue)
            ChangeIsOpenEnded(request.IsOpenEnded.Value);
        return this;
    }

    public void ChangeQuestionText(string? newText)
    {
        if (string.IsNullOrWhiteSpace(newText))
            throw new ArgumentNullException(newText);
        if (newText == QuestionText)
            return;

        QuestionText = newText;
    }

    public void ChangeRightAnswer(string? newAnswer)
    {
        if (!IsOpenEnded && string.IsNullOrWhiteSpace(newAnswer))
            throw new ArgumentNullException(newAnswer);
        if (newAnswer?.Trim() == RightAnswer)
            return;

        RightAnswer = newAnswer?.Trim() ?? string.Empty;
    }

    public void ChangeIsOpenEnded(bool isOpenEnded)
    {
        if (IsOpenEnded == isOpenEnded)
            return;

        IsOpenEnded = isOpenEnded;
        if (isOpenEnded)
            RightAnswer = string.Empty;
    }
}
