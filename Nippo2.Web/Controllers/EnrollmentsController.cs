using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data.Repositories;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Web.DTOs.Course;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILearningModuleRepository _learningModuleRepository;
    private readonly IStandardRepository<Question> _questionRepository;
    private readonly ILogger<EnrollmentsController> _logger;

    public EnrollmentsController(
        ICourseEnrollmentRepository enrollmentRepository,
        ICourseRepository courseRepository,
        ILearningModuleRepository learningModuleRepository,
        IStandardRepository<Question> questionRepository,
        ILogger<EnrollmentsController> logger
    )
    {
        _enrollmentRepository = enrollmentRepository;
        _questionRepository = questionRepository;
        _courseRepository = courseRepository;
        _learningModuleRepository = learningModuleRepository;
        _logger = logger;
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<EnrollmentResponse>>> GetMyEnrollments()
    {
        var userId = GetCurrentUserId();
        var enrollments = await _enrollmentRepository.GetUserEnrollmentsAsync(userId);

        var response = new List<EnrollmentResponse>();

        foreach (var enrollment in enrollments)
        {
            var course = await _courseRepository.GetCourseWithModulesByIdAsync(enrollment.CourseId);
            if (course == null)
                continue;

            var learningModules = await _learningModuleRepository.GetByCourseIdWithLessonsAsync(enrollment.CourseId);
            var totalLessons = learningModules.Sum(m => m.Lessons.Count);

            response.Add(
                new EnrollmentResponse(
                    enrollment.Id,
                    enrollment.CourseId,
                    course.Name,
                    enrollment.EnrolledAt,
                    enrollment.GetCompletedLessonsCount(),
                    totalLessons,
                    enrollment.IsActive
                )
            );
        }

        return Ok(response);
    }

    [HttpGet("{courseId:guid}")]
    [Authorize]
    public async Task<ActionResult<EnrollmentResponse>> GetEnrollmentStatus(Guid courseId)
    {
        var userId = GetCurrentUserId();
        var enrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);

        if (enrollment == null)
        {
            return NotFound($"Запись на курс не найдена");
        }

        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId);
        if (course == null)
        {
            return NotFound($"Курс не найден");
        }

        var learningModules = await _learningModuleRepository.GetByCourseIdWithLessonsAsync(courseId);
        var totalLessons = learningModules.Sum(m => m.Lessons.Count);

        return Ok(
            new EnrollmentResponse(
                enrollment.Id,
                enrollment.CourseId,
                course.Name,
                enrollment.EnrolledAt,
                enrollment.GetCompletedLessonsCount(),
                totalLessons,
                enrollment.IsActive
            )
        );
    }

    [HttpPost("{courseId:guid}")]
    [Authorize]
    public async Task<ActionResult<EnrollmentResponse>> Enroll(Guid courseId)
    {
        var userId = GetCurrentUserId();

        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId);
        if (course == null)
        {
            return NotFound($"Курс не найден");
        }

        if (!course.IsPublished)
        {
            return BadRequest("Нельзя записаться на неопубликованный курс");
        }

        if (course.AuthorId == userId)
        {
            return BadRequest("Нельзя записаться на свой собственный курс");
        }

        var existingEnrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);
        if (existingEnrollment != null && existingEnrollment.IsActive)
        {
            return BadRequest("Вы уже записаны на этот курс");
        }

        var enrollment = await _enrollmentRepository.EnrollAsync(userId, courseId);

        var learningModules = await _learningModuleRepository.GetByCourseIdWithLessonsAsync(courseId);
        var totalLessons = learningModules.Sum(m => m.Lessons.Count);

        _logger.LogInformation("Пользователь {UserId} записался на курс {CourseId}", userId, courseId);

        return CreatedAtAction(
            nameof(GetEnrollmentStatus),
            new { courseId },
            new EnrollmentResponse(
                enrollment.Id,
                enrollment.CourseId,
                course.Name,
                enrollment.EnrolledAt,
                0,
                totalLessons,
                enrollment.IsActive
            )
        );
    }

    [HttpDelete("{courseId:guid}")]
    [Authorize]
    public async Task<IActionResult> Unenroll(Guid courseId)
    {
        var userId = GetCurrentUserId();

        var enrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);
        if (enrollment == null)
        {
            return NotFound($"Запись на курс не найдена");
        }

        await _enrollmentRepository.UnenrollAsync(userId, courseId);

        _logger.LogInformation("Пользователь {UserId} отписался от курса {CourseId}", userId, courseId);

        return NoContent();
    }

    [HttpPost("{courseId:guid}/lessons/{lessonId:guid}/complete")]
    [Authorize]
    public async Task<ActionResult<LessonProgressResponse>> MarkLessonCompleted(Guid courseId, Guid lessonId)
    {
        var userId = GetCurrentUserId();

        var enrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);
        if (enrollment == null)
        {
            return NotFound("Вы не записаны на этот курс");
        }

        var lessonProgress = await _enrollmentRepository.MarkLessonCompletedAsync(enrollment.Id, lessonId);

        return Ok(
            new LessonProgressResponse(
                lessonProgress.Id,
                lessonProgress.LessonId,
                lessonProgress.IsCompleted,
                lessonProgress.CompletedAt
            )
        );
    }

    [HttpGet("{courseId:guid}/progress")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<LessonProgressResponse>>> GetCourseProgress(Guid courseId)
    {
        var userId = GetCurrentUserId();

        var enrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);
        if (enrollment == null)
        {
            return NotFound("Вы не записаны на этот курс");
        }

        var progress = await _enrollmentRepository.GetEnrollmentProgressAsync(enrollment.Id);

        return Ok(progress.Select(p => new LessonProgressResponse(p.Id, p.LessonId, p.IsCompleted, p.CompletedAt)));
    }

    [HttpPost("{courseId:guid}/questions/answer")]
    [Authorize]
    public async Task<ActionResult<QuestionAnswerResponse>> SubmitAnswer(
        Guid courseId,
        [FromBody] QuestionAnswerRequest request
    )
    {
        var userId = GetCurrentUserId();

        var enrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);
        if (enrollment == null)
        {
            return NotFound("Вы не записаны на этот курс");
        }

        if (string.IsNullOrWhiteSpace(request.Answer))
        {
            return BadRequest("Ответ не может быть пустым");
        }

        var remainingAttempts = await _enrollmentRepository.GetRemainingAttemptsAsync(
            enrollment.Id,
            request.QuestionId
        );

        if (remainingAttempts <= 0)
        {
            return BadRequest("У вас закончились попытки для этого вопроса");
        }

        var attempt = await _enrollmentRepository.SubmitAnswerAsync(enrollment.Id, request.QuestionId, request.Answer);

        _logger.LogInformation(
            "Пользователь {UserId} ответил на вопрос {QuestionId} в курсе {CourseId}. Ответ: '{Answer}', Верно: {IsCorrect}",
            userId,
            request.QuestionId,
            courseId,
            request.Answer,
            attempt.IsCorrect
        );

        var newRemainingAttempts = await _enrollmentRepository.GetRemainingAttemptsAsync(
            enrollment.Id,
            request.QuestionId
        );

        var question = await _questionRepository.FirstOrDefaultAsync(q => q.Id == request.QuestionId);
        var isOpenEnded = question?.IsOpenEnded ?? false;

        return Ok(
            new QuestionAnswerResponse(
                attempt.Id,
                attempt.QuestionId,
                attempt.Answer,
                attempt.IsCorrect,
                newRemainingAttempts,
                isOpenEnded
            )
        );
    }

    [HttpGet("{courseId:guid}/questions/attempts")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<QuestionAttemptDto>>> GetAllQuestionAttempts(Guid courseId)
    {
        var userId = GetCurrentUserId();

        var enrollment = await _enrollmentRepository.GetEnrollmentAsync(userId, courseId);
        if (enrollment == null)
        {
            return NotFound("Вы не записаны на этот курс");
        }

        var attempts = await _enrollmentRepository.GetAllQuestionAttemptsAsync(enrollment.Id);

        var attemptsByQuestion = attempts
            .GroupBy(a => a.QuestionId)
            .Select(g =>
            {
                var latest = g.OrderByDescending(a => a.CreatedAt).First();
                return new QuestionAttemptDto(
                    g.Key,
                    latest.Answer,
                    latest.IsCorrect,
                    g.Count(),
                    g.Max(a => a.CreatedAt),
                    latest.Grade,
                    latest.IsGraded,
                    latest.GradedAt
                );
            })
            .ToList();

        return Ok(attemptsByQuestion);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }
}
