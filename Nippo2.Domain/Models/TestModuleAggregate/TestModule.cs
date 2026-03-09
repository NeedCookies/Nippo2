using Nippo2.Domain.DTOs.Course;

namespace Nippo2.Domain.Models.CourseAggregate;

public class TestModule : ModuleBase
{
    public TestModule(Course course, CreateTestModuleRequest createRequest)
        : base(course)
    {
        Type = ModuleType.Testing;
        Name = createRequest.Name;
        MaxAttempts = createRequest.MaxAttempts;

        Questions = [];
    }

    protected TestModule()
        : base()
    {
        Questions = [];
    }

    public List<Question> Questions { get; private set; }

    public int MaxAttempts { get; private set; }

    public TestModule UpdateInfo(UpdateTestModuleRequest updateRequest)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(updateRequest.Name);

        Name = updateRequest.Name;

        if (updateRequest.MaxAttempts.HasValue && updateRequest.MaxAttempts > 0)
            MaxAttempts = updateRequest.MaxAttempts.Value;

        return this;
    }

    public List<Question> AddQuestionToModule(Question question)
    {
        if (Questions.Find(q => q.Id == question.Id) != null || _innerItemsOrder.TryGetValue(question.Id, out var val))
            throw new ArgumentException($"Question {question.QuestionText} already in module");

        Questions.Add(question);
        _innerItemsOrder.Add(question.Id, _innerItemsOrder.Count);
        return Questions;
    }
}
