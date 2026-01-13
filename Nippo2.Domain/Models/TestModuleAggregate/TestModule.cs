namespace Nippo2.Domain.Models.CourseAggregate;

public class TestModule : ModuleBase
{
    public TestModule(Course course)
        : base(course)
    {
        Type = ModuleType.Testing;
    }

    public List<Question> Questions { get; private set; } = null!;

    public int MaxAttepts { get; private set; }
}
