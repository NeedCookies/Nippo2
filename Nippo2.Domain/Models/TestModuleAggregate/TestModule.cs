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
    }

    protected TestModule()
        : base() { }

    public List<Question> Questions { get; private set; } = null!;

    public int MaxAttempts { get; private set; }

    public TestModule UpdateInfo(UpdateTestModuleRequest updateRequest)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(updateRequest.Name);

        Name = updateRequest.Name;

        if (updateRequest.MaxAttempts.HasValue && updateRequest.MaxAttempts > 0)
            MaxAttempts = updateRequest.MaxAttempts.Value;

        return this;
    }
}
