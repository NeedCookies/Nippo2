namespace Nippo2.Application.DTOs.Course;

public sealed record UpdateCourseRequest(string? Name = null, string? Description = null);
