using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface ICourseRepository : IStandardRepository<Course>
{
    Task<IEnumerable<Course>> GetCoursesWithModulesAsync(int page = 1, int pageSize = 20, string? search = null);

    Task<Course?> GetCourseWithModulesByIdAsync(Guid id);

    Task<IEnumerable<Course>> GetAuthorCoursesAsync(Guid authorId);

    Task<int> GetCoursesCountAsync(string? search = null);

    Task<Course?> GetCourseWithModulesByIdAsync(Guid id, Guid authorId);
}
