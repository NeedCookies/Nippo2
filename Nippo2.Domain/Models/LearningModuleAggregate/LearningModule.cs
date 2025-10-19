namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Module that will contain theoretical materials in lessons.
/// </summary>
public class LearningModule : ModuleBase
{
    public List<Lesson> Lessons { get; protected set; } = [];
}
