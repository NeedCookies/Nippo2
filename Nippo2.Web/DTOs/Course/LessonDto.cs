namespace Nippo2.Application.DTOs.Course;

public sealed record LessonDto(
    Guid Id,
    string Name,
    string? Text,
    IReadOnlyCollection<string> ImageUrls,
    IReadOnlyCollection<string> VideoUrls,
    int? Order
);

public sealed record CreateLessonRequest(
    string Name,
    string? Text = null,
    List<string>? ImageUrls = null,
    List<string>? VideoUrls = null
);

public sealed record UpdateLessonRequest(
    string? Name = null,
    string? Text = null,
    List<string>? ImageUrls = null,
    List<string>? VideoUrls = null
);
