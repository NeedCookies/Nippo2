namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Module that will contain theoretical materials in lessons.
/// </summary>
public class LearningModule : ModuleBase
{
    public LearningModule(Course course)
        : base(course)
    {
        Type = ModuleType.Learning;
    }

    public List<Lesson> Lessons { get; protected set; } = [];
}
