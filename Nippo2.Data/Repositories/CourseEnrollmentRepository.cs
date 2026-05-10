using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

/// <summary>
/// Репозиторий для управления записями студентов на курсы и их прогрессом.
/// </summary>
/// <remarks>
/// <b>Типы вопросов в системе:</b>
/// <list type="number">
///     <item>
///         <term>Обычные вопросы (IsOpenEnded = false)</term>
///         <description>
///             Вопросы с автоматической проверкой. Студент отправляет ответ, система
///             сравнивает его с правильным ответом (RightAnswer) без учета регистра.
///             При правильном ответе IsCorrect = true.
///         </description>
///     </item>
///     <item>
///         <term>Открытые вопросы (IsOpenEnded = true)</term>
///         <description>
///             Вопросы с ручной проверкой автором курса. Студент отправляет ответ,
///             но автоматическая проверка не выполняется (IsCorrect всегда false).
///             Автор курса позже оценивает ответ вручную (Grade: 0-100).
///             После выставления оценки: IsGraded = true, GradedAt = дата проверки.
///         </description>
///     </item>
/// </list>
/// </remarks>
public class CourseEnrollmentRepository : ICourseEnrollmentRepository
{
    private readonly AppDbContext _db;

    public CourseEnrollmentRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Записывает студента на курс. При повторной записи (если студент ранее отписался)
    /// реактивирует существующую запись, удаляя старый прогресс.
    /// </summary>
    /// <param name="userId">ID пользователя</param>
    /// <param name="courseId">ID курса</param>
    /// <returns>Созданная или реактивированная запись на курс</returns>
    public async Task<CourseEnrollment> EnrollAsync(Guid userId, Guid courseId)
    {
        var existingEnrollment = await _db
            .CourseEnrollments.Include(e => e.LessonProgress)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsActive);

        if (existingEnrollment != null)
        {
            var lessonProgressToRemove = existingEnrollment.LessonProgress.ToList();
            _db.LessonProgress.RemoveRange(lessonProgressToRemove);

            existingEnrollment.Reactivate();
            await _db.SaveChangesAsync();
            return existingEnrollment;
        }

        var enrollment = new CourseEnrollment(userId, courseId);
        var result = await _db.CourseEnrollments.AddAsync(enrollment);
        await _db.SaveChangesAsync();
        return result.Entity;
    }

    /// <summary>
    /// Проверяет, записан ли пользователь на курс.
    /// </summary>
    /// <param name="userId">ID пользователя</param>
    /// <param name="courseId">ID курса</param>
    /// <returns>true, если пользователь активен на курсе</returns>
    public async Task<bool> IsEnrolledAsync(Guid userId, Guid courseId)
    {
        return await _db.CourseEnrollments.AnyAsync(e => e.UserId == userId && e.CourseId == courseId && e.IsActive);
    }

    /// <summary>
    /// Получает активную запись студента на курс вместе с прогрессом по урокам.
    /// </summary>
    /// <param name="userId">ID пользователя</param>
    /// <param name="courseId">ID курса</param>
    /// <returns>Запись на курс или null, если не найдена</returns>
    public async Task<CourseEnrollment?> GetEnrollmentAsync(Guid userId, Guid courseId)
    {
        return await _db
            .CourseEnrollments.Include(e => e.LessonProgress)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && e.IsActive);
    }

    public async Task<IEnumerable<CourseEnrollment>> GetUserEnrollmentsAsync(Guid userId)
    {
        var enrollments = await _db.CourseEnrollments.Where(e => e.UserId == userId && e.IsActive).ToListAsync();

        foreach (var enrollment in enrollments)
        {
            var lessonProgress = await _db.LessonProgress.Where(lp => lp.EnrollmentId == enrollment.Id).ToListAsync();

            var field = typeof(CourseEnrollment).GetProperty("_lessonProgress");
            field?.SetValue(enrollment, lessonProgress);
        }

        return enrollments;
    }

    public async Task<IEnumerable<CourseEnrollment>> GetCourseEnrollmentsAsync(Guid courseId)
    {
        return await _db.CourseEnrollments.Where(e => e.CourseId == courseId && e.IsActive).ToListAsync();
    }

    public async Task<int> GetCourseEnrollmentCountAsync(Guid courseId)
    {
        return await _db.CourseEnrollments.CountAsync(e => e.CourseId == courseId && e.IsActive);
    }

    public async Task UnenrollAsync(Guid userId, Guid courseId)
    {
        var enrollment = await _db.CourseEnrollments.FirstOrDefaultAsync(e =>
            e.UserId == userId && e.CourseId == courseId && e.IsActive
        );

        if (enrollment != null)
        {
            enrollment.Unenroll();
            await _db.SaveChangesAsync();
        }
    }

    public async Task<LessonProgress> MarkLessonCompletedAsync(Guid enrollmentId, Guid lessonId)
    {
        var existing = await _db.LessonProgress.FirstOrDefaultAsync(lp =>
            lp.EnrollmentId == enrollmentId && lp.LessonId == lessonId
        );

        if (existing != null)
        {
            existing.MarkCompleted();
            await _db.SaveChangesAsync();
            return existing;
        }

        var lessonProgress = new LessonProgress(enrollmentId, lessonId);
        lessonProgress.MarkCompleted();
        var result = await _db.LessonProgress.AddAsync(lessonProgress);
        await _db.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<IEnumerable<LessonProgress>> GetEnrollmentProgressAsync(Guid enrollmentId)
    {
        return await _db.LessonProgress.Where(lp => lp.EnrollmentId == enrollmentId).ToListAsync();
    }

    public async Task<bool> IsLessonCompletedAsync(Guid enrollmentId, Guid lessonId)
    {
        return await _db.LessonProgress.AnyAsync(lp =>
            lp.EnrollmentId == enrollmentId && lp.LessonId == lessonId && lp.IsCompleted
        );
    }

    /// <summary>
    /// Отправляет ответ студента на вопрос.
    /// </summary>
    /// <remarks>
    /// <b>Логика проверки:</b>
    /// <ul>
    ///     <li>Для обычных вопросов (IsOpenEnded = false): автоматическая проверка через CompareAnswer</li>
    ///     <li>Для открытых вопросов (IsOpenEnded = true): IsCorrect всегда false, требуется ручная проверка автором</li>
    /// </ul>
    /// </remarks>
    /// <param name="enrollmentId">ID записи студента на курс</param>
    /// <param name="questionId">ID вопроса</param>
    /// <param name="answer">Текст ответа студента</param>
    /// <returns>Созданная попытка ответа</returns>
    /// <exception cref="ArgumentException">Если вопрос не найден</exception>
    public async Task<QuestionAttempt> SubmitAnswerAsync(Guid enrollmentId, Guid questionId, string answer)
    {
        var question = await _db.Questions.FindAsync(questionId);
        if (question == null)
            throw new ArgumentException($"Question with ID {questionId} not found");

        var attempt = new QuestionAttempt(enrollmentId, questionId, answer);

        if (!question.IsOpenEnded)
        {
            var isCorrect = question.CheckAnswer(answer);
            if (isCorrect)
            {
                attempt.MarkCorrect();
            }
        }

        var result = await _db.QuestionAttempts.AddAsync(attempt);
        await _db.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<int> GetRemainingAttemptsAsync(Guid enrollmentId, Guid questionId)
    {
        var question = await _db.Questions.Include(q => q.TestModule).FirstOrDefaultAsync(q => q.Id == questionId);

        if (question == null)
            return 0;

        var maxAttempts = question.TestModule.MaxAttempts;
        var attemptsCount = await _db.QuestionAttempts.CountAsync(a =>
            a.EnrollmentId == enrollmentId && a.QuestionId == questionId
        );

        return Math.Max(0, maxAttempts - attemptsCount);
    }

    public async Task<IEnumerable<QuestionAttempt>> GetQuestionAttemptsAsync(Guid enrollmentId, Guid questionId)
    {
        return await _db
            .QuestionAttempts.Where(a => a.EnrollmentId == enrollmentId && a.QuestionId == questionId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<QuestionAttempt>> GetAllQuestionAttemptsAsync(Guid enrollmentId)
    {
        return await _db.QuestionAttempts.Where(a => a.EnrollmentId == enrollmentId).ToListAsync();
    }

    /// <summary>
    /// Получает все попытки ответов студентов на конкретный вопрос.
    /// Используется автором курса для проверки открытых вопросов.
    /// </summary>
    /// <param name="questionId">ID вопроса</param>
    /// <returns>Список попыток с данными о студентах</returns>
    public async Task<IEnumerable<QuestionAttempt>> GetQuestionAttemptsByQuestionIdAsync(Guid questionId)
    {
        return await _db
            .QuestionAttempts.Include(a => a.Enrollment)
                .ThenInclude(e => e.User)
            .Where(a => a.QuestionId == questionId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<QuestionAttempt?> GetQuestionAttemptByIdAsync(Guid attemptId)
    {
        return await _db
            .QuestionAttempts.Include(a => a.Enrollment)
                .ThenInclude(e => e.User)
            .FirstOrDefaultAsync(a => a.Id == attemptId);
    }

    public async Task<QuestionAttempt?> GetQuestionAttemptWithDetailsAsync(Guid attemptId)
    {
        return await _db
            .QuestionAttempts.Include(a => a.Enrollment)
                .ThenInclude(e => e.User)
            .Include(a => a.Question)
                .ThenInclude(q => q.TestModule)
            .FirstOrDefaultAsync(a => a.Id == attemptId);
    }

    /// <summary>
    /// Выставляет оценку за ответ студента на открытый вопрос.
    /// </summary>
    /// <remarks>
    /// После выставления оценки устанавливаются поля:
    /// <ul>
    ///     <li>Grade = оценка (0-100)</li>
    ///     <li>IsGraded = true</li>
    ///     <li>GradedAt = текущее время UTC</li>
    /// </ul>
    /// </remarks>
    /// <param name="attemptId">ID попытки ответа</param>
    /// <param name="grade">Оценка (0-100)</param>
    /// <exception cref="ArgumentException">Если попытка не найдена</exception>
    /// <returns>Task</returns>
    public async Task GradeAnswerAsync(Guid attemptId, int grade)
    {
        var attempt = await _db.QuestionAttempts.FindAsync(attemptId);
        if (attempt == null)
            throw new ArgumentException($"Attempt with ID {attemptId} not found");

        attempt.GradeAnswer(grade);
        await _db.SaveChangesAsync();
    }

    public async Task GradeAnswerWithAiAsync(Guid attemptId, string? aiComment)
    {
        var attempt = await _db.QuestionAttempts.FindAsync(attemptId);
        if (attempt == null)
            throw new ArgumentException($"Attempt with ID {attemptId} not found");

        // AI only provides criteria - teacher sets the final grade
        attempt.SaveAiCriteria(aiComment);
        await _db.SaveChangesAsync();
    }
}
