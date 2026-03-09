using Nippo2.Domain.DTOs.Course;

namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Module that will contain theoretical materials in lessons.
/// </summary>
public class LearningModule : ModuleBase
{
    public LearningModule(Course course, CreateLearningModuleRequest createRequest)
        : base(course)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(createRequest.Name);

        Type = ModuleType.Learning;
        Name = createRequest.Name;
    }

    // Protected constructor for Ef Core
    protected LearningModule()
        : base() { }

    public List<Lesson> Lessons { get; protected set; } = [];

    public LearningModule UpdateInfo(UpdateLearningModuleRequest updateRequest)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(updateRequest.Name);

        Name = updateRequest.Name;
        return this;
    }
}
