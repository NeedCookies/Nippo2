namespace Nippo2.Application.DTOs.Course;

public sealed record CourseDto(
    Guid Id,
    string Name,
    string Description,
    bool IsActive,
    IReadOnlyCollection<ModuleDto> Modules,
    DateTime CreatedAt
);

public sealed record ModuleDto(Guid Id, string Name, string Type, int Order);
