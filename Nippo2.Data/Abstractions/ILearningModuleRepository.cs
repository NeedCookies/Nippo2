using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface ILearningModuleRepository : IStandardRepository<LearningModule>
{
    Task<IEnumerable<LearningModule>> GetByCourseIdAsync(Guid courseId);

    Task<LearningModule?> GetByIdWithLessonsAsync(Guid id);

    Task<IEnumerable<LearningModule>> GetByCourseIdWithLessonsAsync(Guid courseId);

    Task<Lesson> AddLessonAsync(LearningModule module, Lesson lesson);
}
