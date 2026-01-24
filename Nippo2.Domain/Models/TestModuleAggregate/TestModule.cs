namespace Nippo2.Domain.Models.CourseAggregate;

public class TestModule : ModuleBase
{
    public TestModule(Course course)
        : base(course)
    {
        Type = ModuleType.Testing;
    }

    protected TestModule()
        : base() { }

    public List<Question> Questions { get; private set; } = null!;

    public int MaxAttempts { get; private set; }
}
