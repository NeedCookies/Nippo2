using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data.Repositories;
using Nippo2.Domain.DTOs.Course;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Web.DTOs.Course;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/[controller]")]
[Authorize]
public class LearningModulesController : ControllerBase
{
    private readonly ILearningModuleRepository _learningModuleRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILogger<LearningModulesController> _logger;

    public LearningModulesController(
        ILearningModuleRepository learningModuleRepository,
        ICourseRepository courseRepository,
        ILogger<LearningModulesController> logger
    )
    {
        _learningModuleRepository = learningModuleRepository;
        _courseRepository = courseRepository;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules - Get all learning modules in course (full info for authors).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LearningModuleDto>>> GetAll(Guid courseId)
    {
        var modules = await _learningModuleRepository.GetByCourseIdWithLessonsAsync(courseId);

        var learningModules = modules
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
        var modules = await _learningModuleRepository.GetByCourseIdAsync(courseId);

        var learningModules = modules
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new PublicLearningModuleDto(m.Id, m.Name, m.ModuleOrderNumber, m.Lessons.Count));

        return Ok(learningModules);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{id} - Get learning module by id (full info).
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LearningModuleDto>> GetById(Guid courseId, Guid id)
    {
        var module = await _learningModuleRepository.GetByIdWithLessonsAsync(id);

        if (module == null || module.CourseId != courseId)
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
        var module = await _learningModuleRepository.GetByIdWithLessonsAsync(id);

        if (module == null || module.CourseId != courseId)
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
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<LearningModule>> Create(
        Guid courseId,
        [FromBody] CreateLearningModuleRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название модуля обязательно");

        var module = new LearningModule(course, request);
        course.AddModuleToCourse(module);

        await _courseRepository.SaveChangesAsync();
        await _learningModuleRepository.AddAsync(module);
        await _learningModuleRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Учебный модуль {ModuleId} '{ModuleName}' создан в курсе {CourseId} пользователем {UserId}",
            module.Id,
            module.Name,
            courseId,
            userId
        );

        return CreatedAtAction(nameof(GetById), new { courseId, id = module.Id }, module);
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/learningmodules/{id} - Update learning module.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<LearningModule>> Update(
        Guid courseId,
        Guid id,
        [FromBody] UpdateLearningModuleRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<LearningModule>().FirstOrDefault(m => m.Id == id);

        if (module == null)
            return NotFound($"Учебный модуль с ID {id} не найден");

        module.UpdateInfo(request);

        _learningModuleRepository.Update(module);
        await _learningModuleRepository.SaveChangesAsync();

        _logger.LogInformation("Учебный модуль {ModuleId} обновлён пользователем {UserId}", module.Id, userId);

        return Ok(module);
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/learningmodules/{id} - Soft delete learning module.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<LearningModule>().FirstOrDefault(m => m.Id == id);

        if (module == null)
            return NotFound($"Учебный модуль с ID {id} не найден");

        module.Remove();
        _learningModuleRepository.Update(module);
        await _learningModuleRepository.SaveChangesAsync();

        _logger.LogInformation("Учебный модуль {ModuleId} удалён пользователем {UserId}", module.Id, userId);

        return NoContent();
    }

    /// <summary>
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons - Get all lessons in module (full info).
    /// </summary>
    [HttpGet("{moduleId:guid}/lessons")]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetLessons(Guid courseId, Guid moduleId)
    {
        var module = await _learningModuleRepository.GetByIdWithLessonsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lessons = module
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
    /// GET /api/courses/{courseId}/learningmodules/{moduleId}/lessons/public - Get public preview of lessons.
    /// </summary>
    [HttpGet("{moduleId:guid}/lessons/public")]
    public async Task<ActionResult<IEnumerable<PublicLessonPreviewDto>>> GetLessonsPublic(Guid courseId, Guid moduleId)
    {
        var module = await _learningModuleRepository.GetByIdWithLessonsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lessons = module
            .Lessons.OrderBy(l => l.OrderNumber)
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
        var module = await _learningModuleRepository.GetByIdWithLessonsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lesson = module.Lessons.FirstOrDefault(l => l.Id == id);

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
        var module = await _learningModuleRepository.GetByIdWithLessonsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Учебный модуль с ID {moduleId} не найден");

        var lesson = module.Lessons.FirstOrDefault(l => l.Id == id);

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
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Lesson>> CreateLesson(
        Guid courseId,
        Guid moduleId,
        [FromBody] CreateLessonRequest request
    )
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

        module.Lessons.Add(lesson);
        await _learningModuleRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Урок {LessonId} '{LessonName}' создан в модуле {ModuleId} пользователем {UserId}",
            lesson.Id,
            lesson.Name,
            moduleId,
            userId
        );

        return CreatedAtAction(
            nameof(GetLessonById),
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

        var lesson = module.Lessons.FirstOrDefault(l => l.Id == id);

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

        await _learningModuleRepository.SaveChangesAsync();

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

        var lesson = module.Lessons.FirstOrDefault(l => l.Id == id);

        if (lesson == null)
            return NotFound($"Урок с ID {id} не найден");

        lesson.Remove();
        await _learningModuleRepository.SaveChangesAsync();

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
