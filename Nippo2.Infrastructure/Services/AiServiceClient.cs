using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Nippo2.Infrastructure.Abstractions;

namespace Nippo2.Infrastructure.Services;

public class AiServiceClient(HttpClient httpClient, ILogger<AiServiceClient> logger) : IAiServiceClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<AiServiceClient> _logger = logger;

    public async Task<AiGenerateQuestionsResponse> GenerateQuestionsAsync(AiGenerateQuestionsRequest request)
    {
        _logger.LogInformation(
            "Generating {Count} questions via AI service for session {SessionId}",
            request.Count,
            request.SessionId ?? "new"
        );

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/v1/generate-questions", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AiGenerateQuestionsResponse>();

            if (result is null)
            {
                throw new InvalidOperationException("AI service returned null response");
            }

            _logger.LogInformation(
                "Generated {Count} questions for session {SessionId}",
                result.Questions.Count,
                result.SessionId
            );

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to call AI service");
            throw new InvalidOperationException("AI service is unavailable", ex);
        }
    }

    public async Task<AiCheckAnswerResponse> CheckAnswerAsync(AiCheckAnswerRequest request)
    {
        _logger.LogInformation("Checking answer via AI service");

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/v1/check-answer", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AiCheckAnswerResponse>();

            if (result is null)
            {
                throw new InvalidOperationException("AI service returned null response");
            }

            _logger.LogInformation(
                "Answer checked with grade {Grade}",
                result.OverallGrade
            );

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to call AI service");
            throw new InvalidOperationException("AI service is unavailable", ex);
        }
    }
}
