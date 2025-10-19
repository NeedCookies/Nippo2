namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Represents question and right answer for it, which are set by the author.
/// </summary>
public class Task : BaseEntity
{
    public string Question { get; private set; } = null!;

    /// <summary>
    /// Right answer will be given by author of the course.
    /// </summary>
    public string RightAnswer { get; private set; } = null!;

    public Task(string question, string rightAnswer)
    {
        if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(rightAnswer))
            throw new ArgumentNullException("Task must contain question and right answer to compare user answers");

        Question = question;
        RightAnswer = rightAnswer;
    }
}