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
public class TestModulesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<TestModulesController> _logger;

    public TestModulesController(AppDbContext db, ILogger<TestModulesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules - Get all test modules in course (full info for authors).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TestModuleDto>>> GetAll(Guid courseId)
    {
        var course = await _db.Courses.Include(c => c.Modules).FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден");

        var testModules = course
            .Modules.OfType<TestModule>()
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new TestModuleDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.MaxAttempts,
                m.Questions.OrderBy(q => q.OrderNumber)
                    .Select(q => new QuestionDto(
                        q.Id,
                        q.QuestionText,
                        q.OrderNumber
                    ))
                    .ToList()
            ));

        return Ok(testModules);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/public - Get public preview of test modules.
    /// </summary>
    [HttpGet("public")]
    public async Task<ActionResult<IEnumerable<PublicTestModuleDto>>> GetAllPublic(Guid courseId)
    {
        var course = await _db.Courses.Include(c => c.Modules).FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден");

        var testModules = course
            .Modules.OfType<TestModule>()
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new PublicTestModuleDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.MaxAttempts,
                m.Questions.Count
            ));

        return Ok(testModules);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{id} - Get test module by id (full info).
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TestModuleDto>> GetById(Guid courseId, Guid id)
    {
        var module = await _db.TestModules
            .Include(m => m.Questions)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        var moduleDto = new TestModuleDto(
            module.Id,
            module.Name,
            module.ModuleOrderNumber,
            module.MaxAttempts,
            module.Questions.OrderBy(q => q.OrderNumber)
                .Select(q => new QuestionDto(
                    q.Id,
                    q.QuestionText,
                    q.OrderNumber
                ))
                .ToList()
        );

        return Ok(moduleDto);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{id}/public - Get public preview of test module.
    /// </summary>
    [HttpGet("{id:guid}/public")]
    public async Task<ActionResult<PublicTestModuleDto>> GetByIdPublic(Guid courseId, Guid id)
    {
        var module = await _db.TestModules
            .Include(m => m.Questions)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        var moduleDto = new PublicTestModuleDto(
            module.Id,
            module.Name,
            module.ModuleOrderNumber,
            module.MaxAttempts,
            module.Questions.Count
        );

        return Ok(moduleDto);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/testmodules - Create new test module.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<TestModule>> Create(Guid courseId, [FromBody] CreateTestModuleRequest request)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);
        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название модуля обязательно");

        if (request.MaxAttempts <= 0)
            return BadRequest("Максимальное количество попыток должно быть больше 0");

        var module = new TestModule(course);
        SetModuleName(module, request.Name);
        SetMaxAttempts(module, request.MaxAttempts);
        course.AddModuleToCourse(module);

        _db.TestModules.Add(module);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation(
                "Тестовый модуль {ModuleId} '{ModuleName}' создан в курсе {CourseId} пользователем {UserId}",
                module.Id,
                module.Name,
                courseId,
                GetCurrentUserId()
            );

            return CreatedAtAction(nameof(GetById), new { courseId, id = module.Id }, module);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании тестового модуля");
            return StatusCode(500, "Ошибка при сохранении тестового модуля");
        }
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/testmodules/{id} - Update test module.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<TestModule>> Update(Guid courseId, Guid id, [FromBody] UpdateTestModuleRequest request)
    {
        var module = await _db.TestModules
            .Include(m => m.Course)
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (!string.IsNullOrWhiteSpace(request.Name))
            SetModuleName(module, request.Name);

        if (request.MaxAttempts.HasValue)
        {
            if (request.MaxAttempts <= 0)
                return BadRequest("Максимальное количество попыток должно быть больше 0");
            SetMaxAttempts(module, request.MaxAttempts.Value);
        }

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Тестовый модуль {ModuleId} обновлён пользователем {UserId}", module.Id, GetCurrentUserId());

            return Ok(module);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Тестовый модуль был изменён другим пользователем");
        }
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/testmodules/{id} - Soft delete test module.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var module = await _db.TestModules
            .FirstOrDefaultAsync(m => m.Id == id && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        module.Remove();
        await _db.SaveChangesAsync();

        _logger.LogInformation("Тестовый модуль {ModuleId} удалён пользователем {UserId}", module.Id, GetCurrentUserId());

        return NoContent();
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions - Get all questions in module (full info).
    /// </summary>
    [HttpGet("{moduleId:guid}/questions")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetQuestions(Guid courseId, Guid moduleId)
    {
        var module = await _db.TestModules
            .Include(m => m.Questions)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == moduleId && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var questions = module.Questions
            .OrderBy(q => q.OrderNumber)
            .Select(q => new QuestionDto(
                q.Id,
                q.QuestionText,
                q.OrderNumber
            ));

        return Ok(questions);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions/public - Get public preview of questions.
    /// </summary>
    [HttpGet("{moduleId:guid}/questions/public")]
    public async Task<ActionResult<IEnumerable<PublicQuestionPreviewDto>>> GetQuestionsPublic(Guid courseId, Guid moduleId)
    {
        var module = await _db.TestModules
            .Include(m => m.Questions)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == moduleId && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var questions = module.Questions
            .OrderBy(q => q.OrderNumber)
            .Select(q => new PublicQuestionPreviewDto(
                q.Id,
                q.QuestionText,
                q.OrderNumber
            ));

        return Ok(questions);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions/{id} - Get question by id (full info with right answer).
    /// </summary>
    [HttpGet("{moduleId:guid}/questions/{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Question>> GetQuestionById(Guid courseId, Guid moduleId, Guid id)
    {
        var question = await _db.Questions
            .Include(q => q.TestModule)
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == id && q.TestModuleId == moduleId && q.IsActive);

        if (question == null)
            return NotFound($"Вопрос с ID {id} не найден");

        return Ok(question);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/testmodules/{moduleId}/questions - Create new question.
    /// </summary>
    [HttpPost("{moduleId:guid}/questions")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Question>> CreateQuestion(Guid courseId, Guid moduleId, [FromBody] CreateQuestionRequest request)
    {
        var module = await _db.TestModules
            .FirstOrDefaultAsync(m => m.Id == moduleId && m.CourseId == courseId && m.IsActive);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (string.IsNullOrWhiteSpace(request.QuestionText))
            return BadRequest("Текст вопроса обязателен");

        if (string.IsNullOrWhiteSpace(request.RightAnswer))
            return BadRequest("Правильный ответ обязателен");

        var question = new Question(request.QuestionText, request.RightAnswer, module);

        _db.Questions.Add(question);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation(
                "Вопрос {QuestionId} создан в модуле {ModuleId} пользователем {UserId}",
                question.Id,
                moduleId,
                GetCurrentUserId()
            );

            return CreatedAtAction(nameof(GetQuestionById), new { courseId, moduleId, id = question.Id }, question);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании вопроса");
            return StatusCode(500, "Ошибка при сохранении вопроса");
        }
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/testmodules/{moduleId}/questions/{id} - Update question.
    /// </summary>
    [HttpPut("{moduleId:guid}/questions/{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Question>> UpdateQuestion(Guid courseId, Guid moduleId, Guid id, [FromBody] UpdateQuestionRequest request)
    {
        var question = await _db.Questions
            .FirstOrDefaultAsync(q => q.Id == id && q.TestModuleId == moduleId && q.IsActive);

        if (question == null)
            return NotFound($"Вопрос с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        if (!string.IsNullOrWhiteSpace(request.QuestionText))
            question.ChangeQuestionText(request.QuestionText);

        if (!string.IsNullOrWhiteSpace(request.RightAnswer))
        {
            var property = typeof(Question).GetProperty(nameof(Question.RightAnswer));
            property?.SetValue(question, request.RightAnswer);
        }

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Вопрос {QuestionId} обновлён пользователем {UserId}", question.Id, GetCurrentUserId());

            return Ok(question);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Вопрос был изменён другим пользователем");
        }
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/testmodules/{moduleId}/questions/{id} - Soft delete question.
    /// </summary>
    [HttpDelete("{moduleId:guid}/questions/{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> DeleteQuestion(Guid courseId, Guid moduleId, Guid id)
    {
        var question = await _db.Questions
            .FirstOrDefaultAsync(q => q.Id == id && q.TestModuleId == moduleId && q.IsActive);

        if (question == null)
            return NotFound($"Вопрос с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        question.Remove();
        await _db.SaveChangesAsync();

        _logger.LogInformation("Вопрос {QuestionId} удалён пользователем {UserId}", question.Id, GetCurrentUserId());

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }

    private static void SetModuleName(TestModule module, string name)
    {
        var property = typeof(ModuleBase).GetProperty(nameof(ModuleBase.Name));
        property?.SetValue(module, name);
    }

    private static void SetMaxAttempts(TestModule module, int maxAttempts)
    {
        var property = typeof(TestModule).GetProperty(nameof(TestModule.MaxAttempts));
        property?.SetValue(module, maxAttempts);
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
