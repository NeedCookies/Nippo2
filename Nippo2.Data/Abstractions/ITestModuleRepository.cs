using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface ITestModuleRepository : IStandardRepository<TestModule>
{
    Task<IEnumerable<TestModule>> GetByCourseIdAsync(Guid courseId);

    Task<TestModule?> GetByIdWithQuestionsAsync(Guid id);

    Task<IEnumerable<TestModule>> GetByCourseIdWithQuestionsAsync(Guid courseId);

    Task<Question> AddQuestionAsync(TestModule module, Question question);

    Task<IEnumerable<QuestionLessonSource>> GetQuestionLessonLinksAsync(Guid questionId);

    Task UpdateQuestionLessonLinksAsync(Guid questionId, IEnumerable<Guid> lessonIds);
}
