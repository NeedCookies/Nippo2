using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data.Repositories;
using Nippo2.Domain.DTOs.Course;
using Nippo2.Domain.Models.CourseAggregate;
using Nippo2.Infrastructure.Abstractions;
using Nippo2.Web.DTOs.Course;
using Nippo2.Web.DTOs.Verification;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/testmodules/{moduleId:guid}/[controller]")]
[Authorize]
public class QuestionsController(
    ICourseRepository courseRepository,
    IStandardRepository<Question> questionRepository,
    ITestModuleRepository testModuleRepository,
    ICourseEnrollmentRepository enrollmentRepository,
    IAiServiceClient aiServiceClient,
    ILogger<QuestionsController> logger
) : ControllerBase
{
    private readonly IAiServiceClient _aiServiceClient = aiServiceClient;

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
            .Select(q => new QuestionDto(q.Id, q.QuestionText, q.OrderNumber, q.RightAnswer, q.IsOpenEnded));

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

        if (!request.IsOpenEnded && string.IsNullOrWhiteSpace(request.RightAnswer))
            return BadRequest("Правильный ответ обязателен для обычного вопроса");

        var question = new Question(
            request.QuestionText,
            request.RightAnswer ?? string.Empty,
            module,
            request.IsOpenEnded
        );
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

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions/{questionId}/answers - Get all student answers for a question.
    /// </summary>
    [HttpGet("{questionId:guid}/answers")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<IEnumerable<StudentAnswerDto>>> GetStudentAnswers(
        Guid courseId,
        Guid moduleId,
        Guid questionId
    )
    {
        var userId = GetCurrentUserId();
        var course = await courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав");

        var question = await questionRepository.FirstOrDefaultAsync(q => q.Id == questionId);

        if (question == null || question.TestModuleId != moduleId)
            return NotFound($"Вопрос с ID {questionId} не найден");

        var attempts = await enrollmentRepository.GetQuestionAttemptsByQuestionIdAsync(questionId);

        var answers = attempts.Select(a => new StudentAnswerDto(
            a.Id,
            a.EnrollmentId,
            a.Enrollment.User.FirstName + " " + a.Enrollment.User.LastName,
            a.Enrollment.User.Email ?? string.Empty,
            a.Answer,
            a.Grade,
            a.IsGraded,
            a.GradedAt,
            a.CreatedAt
        ));

        return Ok(answers);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/testmodules/{moduleId}/questions/{questionId}/answers/{attemptId}/grade - Grade a student answer.
    /// </summary>
    [HttpPost("{questionId:guid}/answers/{attemptId:guid}/grade")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult> GradeStudentAnswer(
        Guid courseId,
        Guid moduleId,
        Guid questionId,
        Guid attemptId,
        [FromBody] GradeAnswerRequest request
    )
    {
        var userId = GetCurrentUserId();
        var course = await courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);

        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав");

        var question = await questionRepository.FirstOrDefaultAsync(q => q.Id == questionId);

        if (question == null || question.TestModuleId != moduleId)
            return NotFound($"Вопрос с ID {questionId} не найден");

        if (!question.IsOpenEnded)
            return BadRequest("Оценивание доступно только для открытых вопросов");

        if (request.Grade < 2 || request.Grade > 5)
            return BadRequest("Оценка должна быть от 2 до 5");

        try
        {
            await enrollmentRepository.GradeAnswerAsync(attemptId, request.Grade);
        }
        catch (ArgumentException)
        {
            return NotFound($"Попытка с ID {attemptId} не найдена");
        }

        logger.LogInformation(
            "Ответ студента {AttemptId} оценён на {Grade} пользователем {UserId}",
            attemptId,
            request.Grade,
            userId
        );

        return Ok();
    }

    /// <summary>
    /// GET /api/courses/{courseId}/testmodules/{moduleId}/questions/{questionId}/lessons - Get linked lessons for a question.
    /// </summary>
    [HttpGet("{questionId:guid}/lessons")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<GetQuestionLessonsResponse>> GetQuestionLessons(
        Guid courseId,
        Guid moduleId,
        Guid questionId
    )
    {
        try
        {
            var question = await questionRepository.GetByIdAsync(questionId);

            if (question == null || question.TestModuleId != moduleId)
                return NotFound($"Вопрос с ID {questionId} не найден");

            var links = await testModuleRepository.GetQuestionLessonLinksAsync(questionId);

            var response = new GetQuestionLessonsResponse(
                questionId,
                links
                    .Select(l => new QuestionLessonLinkDto(
                        l.LessonId,
                        l.Lesson?.Name ?? string.Empty,
                        l.Lesson?.Text?.Length > 200 ? l.Lesson.Text[..200] + "..." : l.Lesson?.Text ?? string.Empty
                    ))
                    .ToList()
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting question lessons for question {QuestionId}", questionId);
            return StatusCode(500, $"Internal error: {ex.Message}");
        }
    }

    /// <summary>
    /// PUT /api/courses/{courseId}/testmodules/{moduleId}/questions/{questionId}/lessons - Update linked lessons for a question.
    /// </summary>
    [HttpPut("{questionId:guid}/lessons")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<GetQuestionLessonsResponse>> UpdateQuestionLessons(
        Guid courseId,
        Guid moduleId,
        Guid questionId,
        [FromBody] UpdateQuestionLessonsRequest request
    )
    {
        var question = await questionRepository.GetByIdAsync(questionId);

        if (question == null || question.TestModuleId != moduleId)
            return NotFound($"Вопрос с ID {questionId} не найден");

        await testModuleRepository.UpdateQuestionLessonLinksAsync(questionId, request.LessonIds);

        var links = await testModuleRepository.GetQuestionLessonLinksAsync(questionId);

        var response = new GetQuestionLessonsResponse(
            questionId,
            links
                .Select(l => new QuestionLessonLinkDto(
                    l.LessonId,
                    l.Lesson?.Name ?? string.Empty,
                    l.Lesson?.Text?.Length > 200 ? l.Lesson.Text[..200] + "..." : l.Lesson?.Text ?? string.Empty
                ))
                .ToList()
        );

        return Ok(response);
    }

    /// <summary>
    /// POST /api/courses/{courseId}/testmodules/{moduleId}/questions/{questionId}/attempts/{attemptId}/ai-grade - Grade attempt using AI.
    /// </summary>
    [HttpPost("{questionId:guid}/attempts/{attemptId:guid}/ai-grade")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult> GradeWithAi(
        Guid courseId,
        Guid moduleId,
        Guid questionId,
        Guid attemptId
    )
    {
        var userId = GetCurrentUserId();

        var course = await courseRepository.GetCourseWithModulesByIdAsync(courseId, userId);
        if (course == null)
            return NotFound($"Курс с ID {courseId} не найден или у вас нет прав");

        var question = await questionRepository.GetByIdAsync(questionId);
        if (question == null || question.TestModuleId != moduleId)
            return NotFound($"Вопрос с ID {questionId} не найден");

        if (!question.IsOpenEnded)
            return BadRequest("AI-оценивание доступно только для открытых вопросов");

        var attempt = await enrollmentRepository.GetQuestionAttemptByIdAsync(attemptId);
        if (attempt == null || attempt.QuestionId != questionId)
            return NotFound($"Попытка с ID {attemptId} не найдена");

        var links = await testModuleRepository.GetQuestionLessonLinksAsync(questionId);
        if (!links.Any())
            return BadRequest(new { error = "Для возможности автоматической проверки требуется указание контекста. Привяжите уроки к вопросу." });

        var lessonsContent = links
            .Where(l => l.Lesson != null)
            .Select(l => new AiLessonContent(
                l.LessonId.ToString(),
                l.Lesson!.Name,
                l.Lesson.Text ?? string.Empty
            ))
            .ToList();

        var aiRequest = new AiCheckAnswerRequest(
            question.QuestionText,
            attempt.Answer,
            lessonsContent
        );

        var aiResult = await _aiServiceClient.CheckAnswerAsync(aiRequest);

        // AI only provides criteria - teacher sets final grade
        var aiCriteriaJson = System.Text.Json.JsonSerializer.Serialize(new
        {
            criteria = aiResult.Criteria.Select(c => new { c.Name, c.Grade, c.Comment }),
            overallComment = aiResult.OverallComment,
        });

        // Save only AI criteria, NOT final grade (teacher sets that)
        await enrollmentRepository.GradeAnswerWithAiAsync(attemptId, aiCriteriaJson);

        logger.LogInformation(
            "Критерии ИИ для ответа {AttemptId} сохранены. Итоговую оценку ставит преподаватель.",
            attemptId
        );

        return Ok(new
        {
            // No overall grade from AI!
            aiCriteria = aiResult.Criteria,
            aiComment = aiCriteriaJson,
            overallComment = aiResult.OverallComment,
            message = "Критерии сохранены. Итоговую оценку выставляет преподаватель.",
        });
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }
}
