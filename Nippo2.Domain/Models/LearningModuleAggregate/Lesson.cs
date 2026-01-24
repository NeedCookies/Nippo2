namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Lesson contains theoretical materials in the form of text/photos or videos.
/// </summary>
public class Lesson : BaseEntity
{
    public Lesson(string name, LearningModule learningModule)
        : base()
    {
        Name = name;
        LearningModule = learningModule;
        LearningModuleId = learningModule.Id;
    }

    protected Lesson()
        : base() { }

    public Guid LearningModuleId { get; private set; }

    public LearningModule LearningModule { get; private set; } = null!;

    public string Name { get; set; } = null!;

    public string Text { get; set; } = null!;

    public List<string> ImageUrls { get; set; } = [];

    public List<string> VideoUrls { get; set; } = [];

    public int? OrderNumber => LearningModule.GetItemOrderNumber(Id);
}
