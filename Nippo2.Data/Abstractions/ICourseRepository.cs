using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface ICourseRepository : IStandardRepository<Course>
{
    Task<IEnumerable<Course>> GetCoursesWithModulesAsync();

    Task<Course?> GetCourseWithModulesByIdAsync(Guid id);

    Task<IEnumerable<Course>> GetAuthorCoursesAsync(Guid authorId);
}
