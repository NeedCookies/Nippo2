using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nippo2.Application.DTOs.Course;
using Nippo2.Data;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<CoursesController> _logger;

    public CoursesController(AppDbContext db, ILogger<CoursesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// POST /api/courses/{id}/modules/learning - Create learning module in course.
    /// </summary>
    [HttpPost("{courseId:guid}/modules/learning")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<LearningModule>> CreateLearningModule(
        Guid courseId,
        [FromBody] CreateLearningModuleRequest request
    )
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

            return CreatedAtAction(nameof(GetById), new { courseId }, module);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании учебного модуля");
            return StatusCode(500, "Ошибка при сохранении учебного модуля");
        }
    }

    /// <summary>
    /// POST /api/courses/{id}/modules/testing - Create test module in course.
    /// </summary>
    [HttpPost("{id:guid}/modules/testing")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<TestModule>> CreateTestModule(Guid id, [FromBody] CreateTestModuleRequest request)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (course == null)
            return NotFound($"Курс с ID {id} не найден");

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
                id,
                GetCurrentUserId()
            );

            return CreatedAtAction(nameof(GetById), new { id }, module);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании тестового модуля");
            return StatusCode(500, "Ошибка при сохранении тестового модуля");
        }
    }

    /// <summary>
    /// GET /api/courses - Get all active courses.
    /// </summary>
    /// <param name="page">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="search">Course name to search by.</param>
    /// <returns>Collection of courses.</returns>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Course>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null
    )
    {
        var baseQuery = _db.Courses.Where(c => c.IsActive).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            baseQuery = baseQuery.Where(c => c.Name.Contains(search) || c.Description.Contains(search));

        var totalCount = await baseQuery.CountAsync();

        var courses = await baseQuery.OrderBy(c => c.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        Response.Headers.Append("X-Total-Count", totalCount.ToString(CultureInfo.InvariantCulture));
        Response.Headers.Append("X-Page", page.ToString(CultureInfo.InvariantCulture));
        Response.Headers.Append("X-Page-Size", pageSize.ToString(CultureInfo.InvariantCulture));

        return Ok(courses);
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
        var course = await _db
            .Courses.Include(c => c.Modules)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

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
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<Course>> Create([FromBody] CreateCourseRequest request)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Название курса обязательно");

        if (string.IsNullOrWhiteSpace(request.Description))
            return BadRequest("Описание курса обязательно");

        var course = new Course(request.Name, request.Description);

        // TODO: Добавить AuthorId в модель Course
        // course.AuthorId = userId;

        _db.Courses.Add(course);

        try
        {
            await _db.SaveChangesAsync();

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
    [Authorize(Roles = "Author,Admin")]
    public async Task<ActionResult<Course>> Update(Guid id, [FromBody] UpdateCourseRequest request)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден");

        if (!CanUserEditCourse()) // TODO need to check by course id.
            return Forbid();

        if (!string.IsNullOrWhiteSpace(request.Name))
            course.ChangeName(request.Name);

        if (!string.IsNullOrWhiteSpace(request.Description))
            course.ChangeDescription(request.Description);

        try
        {
            await _db.SaveChangesAsync();

            _logger.LogInformation("Курс {CourseId} обновлён пользователем {UserId}", course.Id, GetCurrentUserId());

            return Ok(course);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Курс был изменён другим пользователем");
        }
    }

    /// <summary>
    /// DELETE /api/courses/{id} - Soft delete.
    /// </summary>
    /// <param name="id">Id of the deleted course.</param>
    /// <returns>Null.</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Author,Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        if (course == null)
            return NotFound($"Курс с ID {id} не найден");

        if (!CanUserEditCourse())
            return Forbid();

        course.Remove(); // IsActive = false

        await _db.SaveChangesAsync();

        _logger.LogInformation("Курс {CourseId} удалён пользователем {UserId}", course.Id, GetCurrentUserId());

        return NoContent();
    }

    /// <summary>
    /// PATCH /api/courses/{id}/restore - Restore deleted course.
    /// </summary>
    /// <param name="id">Id of the deleted course.</param>
    /// <returns>Null.</returns>
    [HttpPatch("{id:guid}/restore")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Restore(Guid id)
    {
        var course = await _db.Courses.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id && !c.IsActive);

        if (course == null)
            return NotFound($"Удалённый курс с ID {id} не найден");

        var property = typeof(BaseEntity).GetProperty("IsActive");
        property?.SetValue(course, true);

        await _db.SaveChangesAsync();

        _logger.LogInformation("Курс {CourseId} восстановлен администратором {UserId}", course.Id, GetCurrentUserId());

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }

    private bool CanUserEditCourse()
    {
        if (User.IsInRole("Admin"))
            return true;

        // TODO: Проверка автора после добавления AuthorId
        // var userId = GetCurrentUserId();
        // var course = await _db.Courses
        //     .Where(c => c.Id == courseId && c.AuthorId == userId)
        //     .Select(c => c.Id)
        //     .FirstOrDefaultAsync();
        // return course != Guid.Empty;

        return User.IsInRole("Author");
    }

    private static void SetModuleName<T>(T module, string name)
        where T : ModuleBase
    {
        var property = typeof(ModuleBase).GetProperty(nameof(ModuleBase.Name));
        property?.SetValue(module, name);
    }

    private static void SetMaxAttempts(TestModule module, int maxAttempts)
    {
        var property = typeof(TestModule).GetProperty(nameof(TestModule.MaxAttempts));
        property?.SetValue(module, maxAttempts);
    }
}
