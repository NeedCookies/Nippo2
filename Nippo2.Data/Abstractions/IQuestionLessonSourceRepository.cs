using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface IQuestionLessonSourceRepository : IStandardRepository<QuestionLessonSource>
{
    Task<IEnumerable<QuestionLessonSource>> GetByQuestionIdAsync(Guid questionId);

    Task<IEnumerable<Lesson>> GetLessonsByQuestionIdAsync(Guid questionId);

    Task<IEnumerable<QuestionLessonSource>> GetByCourseIdAsync(Guid courseId);

    Task DeleteByQuestionIdAsync(Guid questionId);

    Task<bool> ExistsAsync(Guid questionId, Guid lessonId);
}
