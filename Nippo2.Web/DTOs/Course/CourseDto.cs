namespace Nippo2.Web.DTOs.Course;

public sealed record CourseDto(
    Guid Id,
    string Name,
    string Description,
    bool IsActive,
    bool IsPublished,
    IReadOnlyCollection<ModuleDto> Modules,
    DateTime CreatedAt
);

public sealed record ModuleDto(Guid Id, string Name, string Type, int Order);
