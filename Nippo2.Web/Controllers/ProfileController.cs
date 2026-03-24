using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data;
using Nippo2.Data.Repositories;
using Nippo2.Domain.Models.User;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ICourseRepository _courseRepository;
    private readonly AppDbContext _db;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(
        UserManager<AppUser> userManager,
        ICourseRepository courseRepository,
        AppDbContext db,
        ILogger<ProfileController> logger
    )
    {
        _userManager = userManager;
        _courseRepository = courseRepository;
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/profile - Get current user profile.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> GetProfile()
    {
        var userId = GetCurrentUserId();
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            return NotFound("Пользователь не найден");

        return Ok(
            new ProfileResponse
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Nickname = user.Nickname,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
            }
        );
    }

    /// <summary>
    /// PUT /api/profile - Update current user profile.
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<ProfileResponse>> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = GetCurrentUserId();
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            return NotFound("Пользователь не найден");

        if (!string.IsNullOrWhiteSpace(request.FirstName))
        {
            var firstNameProperty = typeof(AppUser).GetProperty(nameof(AppUser.FirstName));
            firstNameProperty?.SetValue(user, request.FirstName);
        }

        if (!string.IsNullOrWhiteSpace(request.LastName))
        {
            var lastNameProperty = typeof(AppUser).GetProperty(nameof(AppUser.LastName));
            lastNameProperty?.SetValue(user, request.LastName);
        }

        if (!string.IsNullOrWhiteSpace(request.Nickname))
        {
            var nicknameProperty = typeof(AppUser).GetProperty(nameof(AppUser.Nickname));
            nicknameProperty?.SetValue(user, request.Nickname);
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var emailProperty = typeof(AppUser).GetProperty(nameof(AppUser.Email));
            emailProperty?.SetValue(user, request.Email);
            user.NormalizedEmail = request.Email.ToUpperInvariant();
            user.UserName = request.Email;
            user.NormalizedUserName = request.Email.ToUpperInvariant();
        }

        user.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Профиль пользователя {UserId} обновлён", userId);

            return Ok(
                new ProfileResponse
                {
                    Id = user.Id,
                    Email = user.Email!,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Nickname = user.Nickname,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении профиля пользователя {UserId}", userId);
            return BadRequest("Ошибка при обновлении профиля");
        }
    }

    /// <summary>
    /// GET /api/profile/courses - Get courses authored by current user.
    /// </summary>
    [HttpGet("courses")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<IEnumerable<CourseResponse>>> GetAuthorCourses()
    {
        var userId = GetCurrentUserId();

        var courses = await _courseRepository.GetAuthorCoursesAsync(userId);

        var response = courses.Select(c => new CourseResponse
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
            IsActive = c.IsActive,
            IsPublished = c.IsPublished,
            Modules = c
                .Modules.OrderBy(m => m.ModuleOrderNumber)
                .Select(m => new ModuleResponse
                {
                    Id = m.Id,
                    Name = m.Name,
                    ModuleOrderNumber = m.ModuleOrderNumber,
                    IsActive = m.IsActive,
                })
                .ToList(),
        });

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

public class ProfileResponse
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Nickname { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}

public class UpdateProfileRequest
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Nickname { get; set; }

    public string? Email { get; set; }
}

public class CourseResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsPublished { get; set; }

    public List<ModuleResponse> Modules { get; set; } = new();
}

public class ModuleResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int ModuleOrderNumber { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
