using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nippo2.Application.DTOs.Course;
using Nippo2.Data;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/[controller]")]
[Authorize]
public class LearningModulesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<LearningModulesController> _logger;

    public LearningModulesController(AppDbContext db, ILogger<LearningModulesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules - Get all learning modules in course (full info for authors).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LearningModuleDto>>> GetAll(Guid courseId)
    {
        var course = await _db.Courses.Include(c => c.Modules).FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден");

        var learningModules = course
            .Modules.OfType<LearningModule>()
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new LearningModuleDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.Lessons.OrderBy(l => l.OrderNumber)
                    .Select(l => new LessonDto(
                        l.Id,
                        l.Name,
                        l.Text,
                        l.ImageUrls.AsReadOnly(),
                        l.VideoUrls.AsReadOnly(),
                        l.OrderNumber
                    ))
                    .ToList()
            ));

        return Ok(learningModules);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/public - Get public preview of learning modules.
    /// </summary>
    [HttpGet("public")]
    public async Task<ActionResult<IEnumerable<PublicLearningModuleDto>>> GetAllPublic(Guid courseId)
    {
        var course = await _db.Courses.Include(c => c.Modules).FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден");

        var learningModules = course
            .Modules.OfType<LearningModule>()
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new PublicLearningModuleDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.Lessons.Count
            ));

        return Ok(learningModules);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{id} - Get learning module by id (full info).
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LearningModuleDto>> GetById(Guid courseId, Guid id)
    {
        var module = await _db
            .LearningModules.Include(m => m.Lessons)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {id} не найден");

        var moduleDto = new LearningModuleDto(
            module.Id,
            module.Name,
            module.ModuleOrderNumber,
            module
                .Lessons.OrderBy(l => l.OrderNumber)
                .Select(l => new LessonDto(
                    l.Id,
                    l.Name,
                    l.Text,
                    l.ImageUrls.AsReadOnly(),
                    l.VideoUrls.AsReadOnly(),
                    l.OrderNumber
                ))
                .ToList()
        );

        return Ok(moduleDto);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{id}/public - Get public preview of learning module.
    /// </summary>
    [HttpGet("{id:guid}/public")]
    public async Task<ActionResult<PublicLearningModuleDto>> GetByIdPublic(Guid courseId, Guid id)
    {
        var module = await _db
            .LearningModules.Include(m => m.Lessons)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {id} не найден");

        var moduleDto = new PublicLearningModuleDto(
            module.Id,
            module.Name,
            module.ModuleOrderNumber,
            module.Lessons.Count
        );

        return Ok(moduleDto);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/learningmodules - Create new learning module.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<LearningModule>> Create(Guid courseId, [FromBody] CreateLearningModuleRequest request)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);
        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название модуля обязательно");

        var module = new LearningModule(course);
        SetModuleName(module, request.Name);
        course.AddModuleToCourse(module);

        _db.LearningModules.Add(module);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation(
                "Учебный модуль {ModuleId} '{ModuleName}' создан в курсе {CourseId} пользователем {UserId}",
                module.Id,
                module.Name,
                courseId,
                GetCurrentUserId()
            );

            return CreatedAtAction(nameof(GetById), new { courseId, id = module.Id }, module);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании учебного модуля");
            return StatusCode(500, "Ошибка при сохранении учебного модуля");
        }
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/learningmodules/{id} - Update learning module.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<LearningModule>> Update(Guid courseId, Guid id, [FromBody] UpdateLearningModuleRequest request)
    {
        var module = await _db.LearningModules
            .Include(m => m.Course)
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (!string.IsNullOrWhiteSpace(request.Name))
            SetModuleName(module, request.Name);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Учебный модуль {ModuleId} обновлён пользователем {UserId}", module.Id, GetCurrentUserId());

            return Ok(module);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Учебный модуль был изменён другим пользователем");
        }
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/learningmodules/{id} - Soft delete learning module.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var module = await _db.LearningModules
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        module.Remove();
        await _db.SaveChangesAsync();

        _logger.LogInformation("Учебный модуль {ModuleId} удалён пользователем {UserId}", module.Id, GetCurrentUserId());

        return NoContent();
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons - Get all lessons in module (full info).
    /// </summary>
    [HttpGet("{moduleId:guid}/lessons")]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetLessons(Guid courseId, Guid moduleId)
    {
        var module = await _db.LearningModules
            .Include(m => m.Lessons)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == moduleId && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lessons = module.Lessons
            .OrderBy(l => l.OrderNumber)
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
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons/public - Get public preview of lessons.
    /// </summary>
    [HttpGet("{moduleId:guid}/lessons/public")]
    public async Task<ActionResult<IEnumerable<PublicLessonPreviewDto>>> GetLessonsPublic(Guid courseId, Guid moduleId)
    {
        var module = await _db.LearningModules
            .Include(m => m.Lessons)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == moduleId && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lessons = module.Lessons
            .OrderBy(l => l.OrderNumber)
            .Select(l => new PublicLessonPreviewDto(
                l.Id,
                l.Name,
                l.OrderNumber,
                string.IsNullOrEmpty(l.Text) ? null : l.Text.Length > 100 ? l.Text[..100] + "..." : l.Text
            ));

        return Ok(lessons);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons/{id} - Get lesson by id (full info).
    /// </summary>
    [HttpGet("{moduleId:guid}/lessons/{id:guid}")]
    public async Task<ActionResult<LessonDto>> GetLessonById(Guid courseId, Guid moduleId, Guid id)
    {
        var lesson = await _db.Lessons
            .Include(l => l.LearningModule)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && l.LearningModuleId == moduleId && l.IsActive);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        var lessonDto = new LessonDto(
            lesson.Id,
            lesson.Name,
            lesson.Text,
            lesson.ImageUrls.AsReadOnly(),
            lesson.VideoUrls.AsReadOnly(),
            lesson.OrderNumber
        );

        return Ok(lessonDto);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons/{id}/public - Get public preview of lesson.
    /// </summary>
    [HttpGet("{moduleId:guid}/lessons/{id:guid}/public")]
    public async Task<ActionResult<PublicLessonPreviewDto>> GetLessonByIdPublic(Guid courseId, Guid moduleId, Guid id)
    {
        var lesson = await _db.Lessons
            .Include(l => l.LearningModule)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && l.LearningModuleId == moduleId && l.IsActive);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        var lessonDto = new PublicLessonPreviewDto(
            lesson.Id,
            lesson.Name,
            lesson.OrderNumber,
            string.IsNullOrEmpty(lesson.Text) ? null : lesson.Text.Length > 100 ? lesson.Text[..100] + "..." : lesson.Text
        );

        return Ok(lessonDto);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/learningmodules/{moduleId}/lessons - Create new lesson.
    /// </summary>
    [HttpPost("{moduleId:guid}/lessons")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<Lesson>> CreateLesson(Guid courseId, Guid moduleId, [FromBody] CreateLessonRequest request)
    {
        var module = await _db.LearningModules
            .FirstOrDefaultAsync(m => m.Id == moduleId && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название урока обязательно");

        var lesson = new Lesson(request.Name, module)
        {
            Text = request.Text ?? string.Empty,
        };

        if (request.ImageUrls != null)
            lesson.ImageUrls.AddRange(request.ImageUrls);

        if (request.VideoUrls != null)
            lesson.VideoUrls.AddRange(request.VideoUrls);

        _db.Lessons.Add(lesson);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation(
                "Урок {LessonId} '{LessonName}' создан в модуле {ModuleId} пользователем {UserId}",
                lesson.Id,
                lesson.Name,
                moduleId,
                GetCurrentUserId()
            );

            return CreatedAtAction(nameof(GetLessonById), new { courseId, moduleId, id = lesson.Id }, lesson);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании урока");
            return StatusCode(500, "Ошибка при сохранении урока");
        }
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/learningmodules/{moduleId}/lessons/{id} - Update lesson.
    /// </summary>
    [HttpPut("{moduleId:guid}/lessons/{id:guid}")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<Lesson>> UpdateLesson(Guid courseId, Guid moduleId, Guid id, [FromBody] UpdateLessonRequest request)
    {
        var lesson = await _db.Lessons
            .FirstOrDefaultAsync(l => l.Id == id && l.LearningModuleId == moduleId && l.IsActive);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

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

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Урок {LessonId} обновлён пользователем {UserId}", lesson.Id, GetCurrentUserId());

            return Ok(lesson);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Урок был изменён другим пользователем");
        }
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/learningmodules/{moduleId}/lessons/{id} - Soft delete lesson.
    /// </summary>
    [HttpDelete("{moduleId:guid}/lessons/{id:guid}")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<IActionResult> DeleteLesson(Guid courseId, Guid moduleId, Guid id)
    {
        var lesson = await _db.Lessons
            .FirstOrDefaultAsync(l => l.Id == id && l.LearningModuleId == moduleId && l.IsActive);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        lesson.Remove();
        await _db.SaveChangesAsync();

        _logger.LogInformation("Урок {LessonId} удалён пользователем {UserId}", lesson.Id, GetCurrentUserId());

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }

    private static void SetModuleName(LearningModule module, string name)
    {
        var property = typeof(ModuleBase).GetProperty(nameof(ModuleBase.Name));
        property?.SetValue(module, name);
    }

    private bool CanUserEditCourse()
    {
        if (User.IsInRole("Admin"))
            return true;

        if (User.IsInRole("Author"))
            return true;

        return false;
    }
}
