using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data.Repositories;
using Nippo2.Domain.DTOs.Course;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/[controller]")]
[Authorize]
public class LessonsController : ControllerBase
{
    private readonly ILearningModuleRepository _learningModuleRepository;
    private readonly IStandardRepository<Lesson> _lessonRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILogger<LessonsController> _logger;

    public LessonsController(
        ILearningModuleRepository learningModuleRepository,
        IStandardRepository<Lesson> lessonRepository,
        ICourseRepository courseRepository,
        ILogger<LessonsController> logger
    )
    {
        _learningModuleRepository = learningModuleRepository;
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/courses/{courseId}/lessons - Get all lessons in course.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetAll(Guid courseId)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на просмотр");

        var learningModules = course.Modules.OfType<LearningModule>().ToList();
        var allLessons = learningModules
            .SelectMany(m => m.Lessons)
            .OrderBy(l => l.OrderNumber)
            .Select(l => new LessonDto(
                l.Id,
                l.Name,
                l.Text,
                l.ImageUrls.AsReadOnly(),
                l.VideoUrls.AsReadOnly(),
                l.OrderNumber
            ));

        return Ok(allLessons);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/lessons/{id} - Get lesson by id.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LessonDto>> GetById(Guid courseId, Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на просмотр");

        var lesson = course.Modules.OfType<LearningModule>().SelectMany(m => m.Lessons).FirstOrDefault(l => l.Id == id);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        return Ok(
            new LessonDto(
                lesson.Id,
                lesson.Name,
                lesson.Text,
                lesson.ImageUrls.AsReadOnly(),
                lesson.VideoUrls.AsReadOnly(),
                lesson.OrderNumber
            )
        );
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons - Get all lessons in learning module.
    /// </summary>
    [HttpGet("learningmodules/{moduleId:guid}")]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetByModule(Guid courseId, Guid moduleId)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на просмотр");

        var module = course.Modules.OfType<LearningModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        // Получаем уроки через репозиторий с Include
        var learningModule = await _learningModuleRepository.GetByIdWithLessonsAsync(moduleId);

        if (learningModule == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lessons = learningModule
            .Lessons.OrderBy(l => l.OrderNumber)
            .Select(l => new LessonDto(
                l.Id,
                l.Name,
                l.Text,
                l.ImageUrls.AsReadOnly(),
                l.VideoUrls.AsReadOnly(),
                l.OrderNumber
            ));

        return Ok(lessons);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/learningmodules/{moduleId}/lessons - Create new lesson.
    /// </summary>
    [HttpPost("learningmodules/{moduleId:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Lesson>> Create(Guid courseId, Guid moduleId, [FromBody] CreateLessonRequest request)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<LearningModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название урока обязательно");

        var lesson = new Lesson(request.Name, module) { Text = request.Text ?? string.Empty };

        if (request.ImageUrls != null)
            lesson.ImageUrls.AddRange(request.ImageUrls);

        if (request.VideoUrls != null)
            lesson.VideoUrls.AddRange(request.VideoUrls);

        module.AddLessonToModule(lesson);

        await _learningModuleRepository.AddLessonAsync(module, lesson);

        _logger.LogInformation(
            "Урок {LessonId} '{LessonName}' создан в модуле {ModuleId} пользователем {UserId}",
            lesson.Id,
            lesson.Name,
            moduleId,
            userId
        );

        return CreatedAtAction(
            nameof(GetByModule),
            new
            {
                courseId,
                moduleId,
                id = lesson.Id,
            },
            lesson
        );
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/learningmodules/{moduleId}/lessons/{id} - Update lesson.
    /// </summary>
    [HttpPut("{moduleId:guid}/lessons/{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Lesson>> UpdateLesson(
        Guid courseId,
        Guid moduleId,
        Guid id,
        [FromBody] UpdateLessonRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<LearningModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lesson = await _lessonRepository.FirstOrDefaultAsync(l => l.Id == id);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        if (!string.IsNullOrWhiteSpace(request.Name))
            lesson.Name = request.Name;

        if (request.Text != null)
            lesson.Text = request.Text;

        if (request.ImageUrls != null)
        {
            lesson.ImageUrls.Clear();
            lesson.ImageUrls.AddRange(request.ImageUrls);
        }

        if (request.VideoUrls != null)
        {
            lesson.VideoUrls.Clear();
            lesson.VideoUrls.AddRange(request.VideoUrls);
        }

        await _lessonRepository.UpdateAsync(lesson);

        _logger.LogInformation("Урок {LessonId} обновлён пользователем {UserId}", lesson.Id, userId);

        return Ok(lesson);
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/learningmodules/{moduleId}/lessons/{id} - Soft delete lesson.
    /// </summary>
    [HttpDelete("{moduleId:guid}/lessons/{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> DeleteLesson(Guid courseId, Guid moduleId, Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<LearningModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lesson = await _lessonRepository.FirstOrDefaultAsync(l => l.Id == id);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        lesson.Remove();

        await _lessonRepository.UpdateAsync(lesson);

        _logger.LogInformation("Урок {LessonId} удалён пользователем {UserId}", lesson.Id, userId);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }
}
