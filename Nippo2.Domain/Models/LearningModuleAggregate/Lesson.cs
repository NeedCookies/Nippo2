namespace Nippo2.Domain.Models.CourseAggregate;

/// <summary>
/// Lesson contains theoretical materials in the form of text/photos or videos.
/// </summary>
public class Lesson : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Text { get; set; } = null!;
    public List<string> ImageUrls = [];
    public List<string> VideoUrls = [];

    public Lesson(string name): base()
    {
        Name = name;
    }
}
