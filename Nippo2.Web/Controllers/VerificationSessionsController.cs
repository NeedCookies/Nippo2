using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Data.Repositories;
using Nippo2.Domain.Models.VerificationSessionAggregate;
using Nippo2.Infrastructure.Abstractions;
using Nippo2.Web.DTOs.Verification;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/sessions")]
[Authorize]
public class VerificationSessionsController(
    IVerificationSessionRepository sessionRepository,
    ICourseEnrollmentRepository enrollmentRepository,
    IQuestionLessonSourceRepository lessonSourceRepository,
    IAiServiceClient aiServiceClient,
    ILogger<VerificationSessionsController> logger
) : ControllerBase
{
    [HttpPost("verification")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<VerificationSessionDto>> CreateVerificationSession(
        [FromBody] CreateVerificationSessionRequest request
    )
    {
        var userId = GetCurrentUserId();

        var attempt = await enrollmentRepository.GetQuestionAttemptWithDetailsAsync(request.AttemptId);
        if (attempt is null)
            return NotFound($"Попытка ответа с ID {request.AttemptId} не найдена");

        var existingSession = await sessionRepository.GetByAttemptIdAsync(request.AttemptId);
        if (existingSession is not null && existingSession.Status != VerificationSessionStatus.Cancelled)
            return BadRequest("Сессия проверки для этого ответа уже существует");

        var lessonSources = await lessonSourceRepository.GetByQuestionIdAsync(attempt.QuestionId);
        var lessons = lessonSources.Select(s => s.Lesson).ToList();

        var lessonContents = lessons
            .Where(l => l != null)
            .Select(l => new AiLessonContent(
                LessonId: l!.Id.ToString(),
                Title: l.Name ?? string.Empty,
                Content: l.Text ?? string.Empty
            ))
            .ToList();

        var aiRequest = new AiGenerateQuestionsRequest(
            QuestionText: attempt.Question?.QuestionText ?? string.Empty,
            StudentAnswer: attempt.Answer ?? string.Empty,
            LessonsContent: lessonContents,
            Count: request.QuestionsCount,
            Difficulty: request.Difficulty
        );

        var aiResponse = await aiServiceClient.GenerateQuestionsAsync(aiRequest);

        var session = new VerificationSession(
            authorId: userId,
            questionAttemptId: request.AttemptId,
            questionsCount: request.QuestionsCount,
            difficulty: request.Difficulty
        );

        var generatedQuestions = aiResponse
            .Questions.Select(
                (q, index) =>
                    new GeneratedQuestion(
                        text: q.Text,
                        expectedKeywords: q.ExpectedKeywords,
                        difficulty: q.Difficulty,
                        focusArea: q.FocusArea
                    )
            )
            .ToList();

        for (int i = 0; i < generatedQuestions.Count; i++)
        {
            generatedQuestions[i].SetOrderNumber(i + 1);
        }

        session.AddQuestions(generatedQuestions);

        await sessionRepository.AddAsync(session);

        logger.LogInformation(
            "Сессия проверки {SessionId} создана автором {AuthorId} для попытки {AttemptId}",
            session.Id,
            userId,
            request.AttemptId
        );

        return CreatedAtAction(nameof(GetVerificationSession), new { id = session.Id }, MapToDto(session));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<VerificationSessionDto>> GetVerificationSession(Guid id)
    {
        var session = await sessionRepository.GetByIdWithQuestionsAsync(id);

        if (session is null)
            return NotFound($"Сессия с ID {id} не найдена");

        return Ok(MapToDto(session));
    }

    [HttpPost("{id:guid}/start")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<VerificationSessionDto>> StartVerificationSession(Guid id)
    {
        var session = await sessionRepository.GetByIdWithQuestionsAsync(id);

        if (session is null)
            return NotFound($"Сессия с ID {id} не найдена");

        try
        {
            session.Start();
            await sessionRepository.UpdateAsync(session);

            logger.LogInformation("Сессия проверки {SessionId} начата", id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok(MapToDto(session));
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<ActionResult<VerificationSessionDto>> CompleteVerificationSession(Guid id)
    {
        var session = await sessionRepository.GetByIdWithQuestionsAsync(id);

        if (session is null)
            return NotFound($"Сессия с ID {id} не найдена");

        try
        {
            session.Complete();
            await sessionRepository.UpdateAsync(session);

            logger.LogInformation("Сессия проверки {SessionId} завершена", id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok(MapToDto(session));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireAuthor")]
    public async Task<IActionResult> CancelVerificationSession(Guid id)
    {
        var session = await sessionRepository.GetByIdWithQuestionsAsync(id);

        if (session is null)
            return NotFound($"Сессия с ID {id} не найдена");

        try
        {
            session.Cancel();
            await sessionRepository.UpdateAsync(session);

            logger.LogInformation("Сессия проверки {SessionId} отменена", id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("Неверный ID пользователя");

        return userId;
    }

    private static VerificationSessionDto MapToDto(VerificationSession session)
    {
        return new VerificationSessionDto(
            Id: session.Id,
            AttemptId: session.QuestionAttemptId,
            QuestionsCount: session.QuestionsCount,
            Difficulty: session.Difficulty,
            Status: session.Status.ToString(),
            CreatedAt: session.CreatedAt,
            StartedAt: session.StartedAt,
            CompletedAt: session.CompletedAt,
            Questions: session
                .GeneratedQuestions.Select(q => new GeneratedQuestionDto(
                    Id: q.Id,
                    Text: q.Text,
                    ExpectedKeywords: q.ExpectedKeywords,
                    Difficulty: q.Difficulty,
                    FocusArea: q.FocusArea,
                    OrderNumber: q.OrderNumber
                ))
                .ToList()
        );
    }
}
