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
public class TestModulesController : ControllerBase
{
    private readonly ITestModuleRepository _testModuleRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ILogger<TestModulesController> _logger;

    public TestModulesController(
        ITestModuleRepository testModuleRepository,
        ICourseRepository courseRepository,
        ILogger<TestModulesController> logger
    )
    {
        _testModuleRepository = testModuleRepository;
        _courseRepository = courseRepository;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules - Get all test modules in course (full info for authors).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TestModuleDto>>> GetAll(Guid courseId)
    {
        var modules = await _testModuleRepository.GetByCourseIdWithQuestionsAsync(courseId);

        var testModules = modules
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new TestModuleDto(
                m.Id,
                m.Name,
                m.ModuleOrderNumber,
                m.MaxAttempts,
                m.Questions.OrderBy(q => q.OrderNumber)
                    .Select(q => new QuestionDto(q.Id, q.QuestionText, q.OrderNumber))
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
        var modules = await _testModuleRepository.GetByCourseIdAsync(courseId);

        var testModules = modules
            .OrderBy(m => m.ModuleOrderNumber)
            .Select(m => new PublicTestModuleDto(m.Id, m.Name, m.ModuleOrderNumber, m.MaxAttempts, m.Questions.Count));

        return Ok(testModules);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{id} - Get test module by id (full info).
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TestModuleDto>> GetById(Guid courseId, Guid id)
    {
        var module = await _testModuleRepository.GetByIdWithQuestionsAsync(id);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        var moduleDto = new TestModuleDto(
            module.Id,
            module.Name,
            module.ModuleOrderNumber,
            module.MaxAttempts,
            module
                .Questions.OrderBy(q => q.OrderNumber)
                .Select(q => new QuestionDto(q.Id, q.QuestionText, q.OrderNumber))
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
        var module = await _testModuleRepository.GetByIdWithQuestionsAsync(id);

        if (module == null || module.CourseId != courseId)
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
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название модуля обязательно");

        if (request.MaxAttempts <= 0)
            return BadRequest("Максимальное количество попыток должно быть больше 0");

        var module = new TestModule(course, request);
        course.AddModuleToCourse(module);

        await _testModuleRepository.AddAsync(module);
        await _testModuleRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Тестовый модуль {ModuleId} '{ModuleName}' создан в курсе {CourseId} пользователем {UserId}",
            module.Id,
            module.Name,
            courseId,
            userId
        );

        return CreatedAtAction(nameof(GetById), new { courseId, id = module.Id }, module);
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/testmodules/{id} - Update test module.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<TestModule>> Update(
        Guid courseId,
        Guid id,
        [FromBody] UpdateTestModuleRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<TestModule>().FirstOrDefault(m => m.Id == id);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        module.UpdateInfo(request);

        _testModuleRepository.Update(module);
        await _testModuleRepository.SaveChangesAsync();

        _logger.LogInformation("Тестовый модуль {ModuleId} обновлён пользователем {UserId}", module.Id, userId);

        return Ok(module);
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/testmodules/{id} - Soft delete test module.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await _courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<TestModule>().FirstOrDefault(m => m.Id == id);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {id} не найден");

        module.Remove();
        await _testModuleRepository.SaveChangesAsync();

        _logger.LogInformation("Тестовый модуль {ModuleId} удалён пользователем {UserId}", module.Id, userId);

        return NoContent();
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions - Get all questions in module (full info).
    /// </summary>
    [HttpGet("{moduleId:guid}/questions")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetQuestions(Guid courseId, Guid moduleId)
    {
        var module = await _testModuleRepository.GetByIdWithQuestionsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var questions = module
            .Questions.OrderBy(q => q.OrderNumber)
            .Select(q => new QuestionDto(q.Id, q.QuestionText, q.OrderNumber));

        return Ok(questions);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions/public - Get public preview of questions.
    /// </summary>
    [HttpGet("{moduleId:guid}/questions/public")]
    public async Task<ActionResult<IEnumerable<PublicQuestionPreviewDto>>> GetQuestionsPublic(
        Guid courseId,
        Guid moduleId
    )
    {
        var module = await _testModuleRepository.GetByIdWithQuestionsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var questions = module
            .Questions.OrderBy(q => q.OrderNumber)
            .Select(q => new PublicQuestionPreviewDto(q.Id, q.QuestionText, q.OrderNumber));

        return Ok(questions);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }
}
