using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public interface ICourseEnrollmentRepository
{
    Task<CourseEnrollment> EnrollAsync(Guid userId, Guid courseId);

    Task<bool> IsEnrolledAsync(Guid userId, Guid courseId);

    Task<CourseEnrollment?> GetEnrollmentAsync(Guid userId, Guid courseId);

    Task<IEnumerable<CourseEnrollment>> GetUserEnrollmentsAsync(Guid userId);

    Task<IEnumerable<CourseEnrollment>> GetCourseEnrollmentsAsync(Guid courseId);

    Task<int> GetCourseEnrollmentCountAsync(Guid courseId);

    Task UnenrollAsync(Guid userId, Guid courseId);

    Task<LessonProgress> MarkLessonCompletedAsync(Guid enrollmentId, Guid lessonId);

    Task<IEnumerable<LessonProgress>> GetEnrollmentProgressAsync(Guid enrollmentId);

    Task<bool> IsLessonCompletedAsync(Guid enrollmentId, Guid lessonId);

    Task<QuestionAttempt> SubmitAnswerAsync(Guid enrollmentId, Guid questionId, string answer);

    Task<int> GetRemainingAttemptsAsync(Guid enrollmentId, Guid questionId);

    Task<IEnumerable<QuestionAttempt>> GetQuestionAttemptsAsync(Guid enrollmentId, Guid questionId);

    Task<IEnumerable<QuestionAttempt>> GetAllQuestionAttemptsAsync(Guid enrollmentId);

    Task<IEnumerable<QuestionAttempt>> GetQuestionAttemptsByQuestionIdAsync(Guid questionId);

    Task<QuestionAttempt?> GetQuestionAttemptByIdAsync(Guid attemptId);

    /// <summary>
    /// Вернет попытку ответа ученика вместе с данными самого ученика а также вопроса и тестового модуля, в котоором находится данный вопрос.
    /// </summary>
    /// <param name="attemptId">Id попытки ответа ученика.</param>
    /// <returns>Вопрос с доп инфой.</returns>
    Task<QuestionAttempt?> GetQuestionAttemptWithDetailsAsync(Guid attemptId);

    Task GradeAnswerAsync(Guid attemptId, int grade);

    /// <summary>
    /// Сохраняет критериальную оценку от AI.
    /// Итоговую оценку (Grade) выставляет ТОЛЬКО преподаватель.
    /// </summary>
    Task GradeAnswerWithAiAsync(Guid attemptId, string? aiComment);
}
