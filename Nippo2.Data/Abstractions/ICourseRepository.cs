using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface ICourseRepository : IStandardRepository<Course>
{
    Task<IEnumerable<Course>> GetCoursesWithModulesAsync(int page = 1, int pageSize = 20, string? search = null);

    Task<IEnumerable<Course>> GetPublishedCoursesAsync(int page = 1, int pageSize = 20, string? search = null);

    Task<int> GetPublishedCoursesCountAsync(string? search = null);

    Task<Course?> GetCourseWithModulesByIdAsync(Guid id);

    Task<Course?> GetCourseWithModulesByIdWithLessonsAsync(Guid id);

    Task<IEnumerable<Course>> GetAuthorCoursesAsync(Guid authorId);

    Task<int> GetCoursesCountAsync(string? search = null);

    Task<Course?> GetCourseWithModulesByIdAsync(Guid id, Guid authorId);

    Task<Course?> GetCourseWithModulesByIdForEditAsync(Guid id, Guid authorId);

    // LearningModule методы
    Task<LearningModule> AddLearningModuleAsync(Course course, LearningModule module);

    Task<IEnumerable<LearningModule>> GetLearningModulesByCourseIdAsync(Guid courseId);

    Task<LearningModule?> GetLearningModuleByIdWithLessonsAsync(Guid id);

    Task<IEnumerable<LearningModule>> GetLearningModulesByCourseIdWithLessonsAsync(Guid courseId);

    // TestModule методы
    Task<TestModule> AddTestModuleAsync(Course course, TestModule module);

    Task<IEnumerable<TestModule>> GetTestModulesByCourseIdAsync(Guid courseId);

    Task<TestModule?> GetTestModuleByIdWithQuestionsAsync(Guid id);

    Task<IEnumerable<TestModule>> GetTestModulesByCourseIdWithQuestionsAsync(Guid courseId);
}
