using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data.Repositories;
using Nippo2.Domain.DTOs.Course;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Web.DTOs.Course;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/testmodules/{moduleId:guid}/[controller]")]
[Authorize]
public class QuestionsController(
    ICourseRepository courseRepository,
    IStandardRepository<Question> questionRepository,
    ITestModuleRepository testModuleRepository,
    ILogger<TestModulesController> logger
) : ControllerBase
{
    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions - Get all questions in module (full info).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetQuestions(Guid courseId, Guid moduleId)
    {
        var module = await courseRepository.GetTestModuleByIdWithQuestionsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var questions = module
            .Questions.OrderBy(q => q.OrderNumber)
            .Select(q => new QuestionDto(q.Id, q.QuestionText, q.OrderNumber, q.RightAnswer));

        return Ok(questions);
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions/public - Get public preview of questions.
    /// </summary>
    [HttpGet("public")]
    public async Task<ActionResult<IEnumerable<PublicQuestionPreviewDto>>> GetQuestionsPublic(
        Guid courseId,
        Guid moduleId
    )
    {
        var module = await courseRepository.GetTestModuleByIdWithQuestionsAsync(moduleId);

        if (module == null || module.CourseId != courseId)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var questions = module
            .Questions.OrderBy(q => q.OrderNumber)
            .Select(q => new PublicQuestionPreviewDto(q.Id, q.QuestionText, q.OrderNumber));

        return Ok(questions);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/testmodules/{moduleId}/questions - Create new question.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Question>> CreateQuestion(
        Guid courseId,
        Guid moduleId,
        [FromBody] CreateQuestionRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<TestModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        if (string.IsNullOrWhiteSpace(request.QuestionText))
            return BadRequest("Текст вопроса обязателен");

        if (string.IsNullOrWhiteSpace(request.RightAnswer))
            return BadRequest("Правильный ответ обязателен");

        var question = new Question(request.QuestionText, request.RightAnswer, module);
        module.AddQuestionToModule(question);

        await testModuleRepository.AddQuestionAsync(module, question);

        logger.LogInformation(
            "Вопрос {QuestionId} создан в модуле {ModuleId} пользователем {UserId}",
            question.Id,
            moduleId,
            userId
        );

        return CreatedAtAction(
            nameof(GetQuestions),
            new
            {
                courseId,
                moduleId,
                id = question.Id,
            },
            question
        );
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/testmodules/{moduleId}/questions - Update question.
    /// </summary>
    [HttpPut]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<Question>> UpdateQuestion(
        Guid courseId,
        Guid moduleId,
        [FromBody] UpdateQuestionRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<TestModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var question = await questionRepository.FirstOrDefaultAsync(q => q.Id == request.QuestionId);

        if (question == null)
            return NotFound($"Вопрос с ID {request.QuestionId} не найден");

        if (!string.IsNullOrWhiteSpace(request.QuestionText))
            question.ChangeQuestionText(request.QuestionText);

        if (!string.IsNullOrWhiteSpace(request.RightAnswer))
            question.ChangeRightAnswer(request.RightAnswer);

        question.UpdateInfo(request);
        await questionRepository.UpdateAsync(question);

        logger.LogInformation("Вопрос {QuestionId} обновлён пользователем {UserId}", question.Id, userId);

        return Ok(question);
    }

    /// <summary>
    /// DELETE /api/courses/{courseId}/testmodules/{moduleId}/questions/{id} - Soft delete question.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> DeleteQuestion(Guid courseId, Guid moduleId, Guid id)
    {
        var userId = GetCurrentUserId();
        var course = await courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав на редактирование");

        var module = course.Modules.OfType<TestModule>().FirstOrDefault(m => m.Id == moduleId);

        if (module == null)
            return NotFound($"Тестовый модуль с ID {moduleId} не найден");

        var question = module.Questions.FirstOrDefault(q => q.Id == id);

        if (question == null)
            return NotFound($"Вопрос с ID {id} не найден");

        question.Remove();

        // TODO add saving

        logger.LogInformation("Вопрос {QuestionId} удалён пользователем {UserId}", question.Id, userId);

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
