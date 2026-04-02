using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nippo2.Data.Repositories;
using Nippo2.Domain.DTOs.Course;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Web.DTOs.Course;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseEnrollmentRepository _enrollmentRepository;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(
        ICourseRepository courseRepository,
        ICourseEnrollmentRepository enrollmentRepository,
        ILogger<CoursesController> logger
    )
    {
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/courses - Get all published courses.
    /// </summary>
    /// <param name="page">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="search">Course name to search by.</param>
    /// <returns>Collection of published courses.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Course>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null
    )
    {
        var courses = await _courseRepository.GetPublishedCoursesAsync(page, pageSize, search);
        var totalCount = await _courseRepository.GetPublishedCoursesCountAsync(search);

        Response.Headers.Append("X-Total-Count", totalCount.ToString(CultureInfo.InvariantCulture));
        Response.Headers.Append("X-Page", page.ToString(CultureInfo.InvariantCulture));
        Response.Headers.Append("X-Page-Size", pageSize.ToString(CultureInfo.InvariantCulture));

        return Ok(courses);
    }

    /// <summary>
    /// GET /api/courses/author - Get all courses for current author (including unpublished).
    /// </summary>
    /// <returns>Collection of author's courses.</returns>
    [HttpGet("author")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<IEnumerable<Course>>> GetAuthorCourses()
    {
        var userId = GetCurrentUserId();
        var courses = await _courseRepository.GetAuthorCoursesAsync(userId);

        return Ok(courses);
    }

    /// <summary>
    /// GET /api/courses/{id}/with-lessons - Get course by id with lessons and questions.
    /// </summary>
    /// <param name="id">Id of the course.</param>
    /// <returns>Course with lessons and questions.</returns>
    [HttpGet("{id:guid}/with-lessons")]
    [Authorize]
    public async Task<ActionResult<CourseWithModulesDto>> GetByIdWithLessons(Guid id)
    {
        var course = await _courseRepository.GetCourseWithModulesByIdWithLessonsAsync(id);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден");

        var learningModules = course
            .Modules.OfType<LearningModule>()
            .Select(m => new LearningModuleWithLessonsDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.IsActive,
                m.Lessons.Select(l => new LessonDetailDto(
                        l.Id,
                        l.Name,
                        l.Text,
                        l.ImageUrls,
                        l.VideoUrls,
                        l.OrderNumber ?? 0
                    ))
                    .ToList()
            ))
            .ToList();

        var testModules = course
            .Modules.OfType<TestModule>()
            .Select(m => new TestModuleWithQuestionsDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.IsActive,
                m.MaxAttempts,
                m.Questions.Select(q => new QuestionDetailDto(q.Id, q.QuestionText, q.OrderNumber ?? 0, q.IsOpenEnded))
                    .ToList()
            ))
            .ToList();

        var dto = new CourseWithModulesDto(
            course.Id,
            course.Name,
            course.Description,
            course.AuthorId,
            course.IsActive,
            course.IsPublished,
            learningModules,
            testModules,
            course.CreatedAt,
            course.UpdatedAt
        );

        return Ok(dto);
    }

    /// <summary>
    /// GET /api/courses/{id}/lessons - Get all lessons from course for question linking.
    /// </summary>
    /// <param name="id">Course ID.</param>
    /// <returns>All lessons from all learning modules in the course.</returns>
    [HttpGet("{id:guid}/lessons")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult> GetCourseLessons(Guid id)
    {
        try
        {
            var course = await _courseRepository.GetCourseWithModulesByIdWithLessonsAsync(id);

            if (course == null)
                return NotFound($"Курс с ID {id} не найден");

            var learningModules = course.Modules.OfType<LearningModule>().ToList();

            // Force load lessons manually
            foreach (var lm in learningModules)
            {
                Console.WriteLine($"=== LM {lm.Id}: {lm.Name}, Lessons: {lm.Lessons?.Count ?? 0} ===");
            }

            var lessons = learningModules
                .SelectMany(m => m.Lessons ?? new List<Lesson>())
                .OrderBy(l => l.OrderNumber)
                .Select(l => new LessonDto(
                    l.Id,
                    l.Name,
                    l.Text,
                    l.ImageUrls.AsReadOnly(),
                    l.VideoUrls.AsReadOnly(),
                    l.OrderNumber
                ))
                .ToList();


            return Ok(lessons);
        }
        catch (Exception ex)
        {
            if (ex.InnerException != null)
            {
                Console.WriteLine($"=== INNER: {ex.InnerException.Message} ===");
            }

            _logger.LogError(ex, "Error getting course lessons for course {CourseId}", id);
            return StatusCode(500, new { error = ex.Message, type = ex.GetType().Name });
        }
    }

    /// <summary>
    /// GET /api/courses/{id} - Get course by id.
    /// </summary>
    /// <param name="id">Id of the course.</param>
    /// <returns>Course with specified id.</returns>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<Course>> GetById(Guid id)
    {
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден");

        return Ok(course);
    }

    /// <summary>
    /// POST /api/courses - Create new course.
    /// </summary>
    /// <param name="request">Request which contains all data for create empty course.</param>
    /// <returns>Created course.</returns>
    [HttpPost]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Course>> Create([FromBody] CreateCourseRequest request)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название курса обязательно");

        if (string.IsNullOrWhiteSpace(request.Description))
            return BadRequest("Описание курса обязательно");

        var course = new Course(request.Name, request.Description, userId);

        try
        {
            await _courseRepository.AddAsync(course);

            _logger.LogInformation(
                "Курс {CourseId} '{CourseName}' создан пользователем {UserId}",
                course.Id,
                course.Name,
                userId
            );

            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании курса");
            return StatusCode(500, "Ошибка при сохранении курса");
        }
    }

    /// <summary>
    /// PUT /api/courses/{id} - Update course.
    /// </summary>
    /// <param name="id">Id of the updated course.</param>
    /// <param name="request">Dto that contains updated course info.</param>
    /// <returns>Updated course info.</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Course>> Update(Guid id, [FromBody] UpdateCourseRequest request)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id, userId);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден или у вас нет прав на редактирование");

        if (!string.IsNullOrWhiteSpace(request.Name))
            course.ChangeName(request.Name);

        if (!string.IsNullOrWhiteSpace(request.Description))
            course.ChangeDescription(request.Description);

        try
        {
            await _courseRepository.UpdateAsync(course);

            _logger.LogInformation("Курс {CourseId} обновлён пользователем {UserId}", course.Id, userId);

            return Ok(course);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex.Message);
            return Conflict("Курс был изменён другим пользователем");
        }
    }

    /// <summary>
    /// DELETE /api/courses/{id} - Soft delete.
    /// </summary>
    /// <param name="id">Id of the deleted course.</param>
    /// <returns>Null.</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id, userId);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден или у вас нет прав на удаление");

        course.Remove(); // IsActive = false

        await _courseRepository.UpdateAsync(course);

        _logger.LogInformation("Курс {CourseId} удалён пользователем {UserId}", course.Id, GetCurrentUserId());

        return NoContent();
    }

    /// <summary>
    /// PATCH /api/courses/{id}/restore - Restore deleted course.
    /// </summary>
    /// <param name="id">Id of the deleted course.</param>
    /// <returns>Null.</returns>
    [HttpPatch("{id:guid}/restore")]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<IActionResult> Restore(Guid id)
    {
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id, GetCurrentUserId());

        if (course == null)
            return NotFound($"Удалённый курс с ID {id} не найден");

        var property = typeof(BaseEntity).GetProperty("IsActive");
        property?.SetValue(course, true);

        await _courseRepository.UpdateAsync(course);

        _logger.LogInformation("Курс {CourseId} восстановлен администратором {UserId}", course.Id, GetCurrentUserId());

        return NoContent();
    }

    /// <summary>
    /// PATCH /api/courses/{id}/publish - Publish course (make it visible to all users).
    /// </summary>
    /// <param name="id">Id of the course to publish.</param>
    /// <returns>Updated course.</returns>
    [HttpPatch("{id:guid}/publish")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Course>> Publish(Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id, userId);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден или у вас нет прав на редактирование");

        try
        {
            course.Publish();
            await _courseRepository.UpdateAsync(course);

            _logger.LogInformation("Курс {CourseId} опубликован пользователем {UserId}", course.Id, userId);

            return Ok(course);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Не удалось опубликовать курс {CourseId}", id);
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// PATCH /api/courses/{id}/unpublish - Unpublish course (hide from public view).
    /// </summary>
    /// <param name="id">Id of the course to unpublish.</param>
    /// <returns>Updated course.</returns>
    [HttpPatch("{id:guid}/unpublish")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Course>> Unpublish(Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id, userId);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден или у вас нет прав на редактирование");

        course.Unpublish();
        await _courseRepository.UpdateAsync(course);

        _logger.LogInformation("Курс {CourseId} скрыт из общего доступа пользователем {UserId}", course.Id, userId);

        return Ok(course);
    }

    /// <summary>
    /// GET /api/courses/{id}/enrollments - Get enrolled students for author's course.
    /// </summary>
    /// <param name="id">Id of the course.</param>
    /// <returns>Collection of enrolled students.</returns>
    [HttpGet("{id:guid}/enrollments")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<IEnumerable<CourseEnrollmentResponse>>> GetCourseEnrollments(Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(id, userId);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден или у вас нет прав на просмотр");

        var enrollments = await _enrollmentRepository.GetCourseEnrollmentsAsync(id);

        var response = enrollments.Select(e => new CourseEnrollmentResponse(
            e.Id,
            e.UserId,
            e.User.Email ?? string.Empty,
            e.User.FirstName ?? string.Empty,
            e.User.LastName ?? string.Empty,
            e.EnrolledAt,
            e.GetCompletedLessonsCount()
        ));

        return Ok(response);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }
}
