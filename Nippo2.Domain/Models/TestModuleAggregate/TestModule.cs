namespace Nippo2.Domain.Models.CourseAggregate;

public class TestModule
{
    public List<Task> Tasks { get; private set; } = null!;

    public int MaxAttepts { get; private set; }
}