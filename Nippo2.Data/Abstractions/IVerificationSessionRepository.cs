using Nippo2.Domain.Models.VerificationSessionAggregate;

namespace Nippo2.Data.Repositories;

public interface IVerificationSessionRepository : IStandardRepository<VerificationSession>
{
    Task<VerificationSession?> GetByIdWithQuestionsAsync(Guid id);

    Task<VerificationSession?> GetByAttemptIdAsync(Guid attemptId);

    Task<IEnumerable<VerificationSession>> GetByAuthorIdAsync(Guid authorId);

    Task AddQuestionsAsync(VerificationSession session, IEnumerable<GeneratedQuestion> questions);

    Task<IEnumerable<GeneratedQuestion>> GetQuestionsBySessionIdAsync(Guid sessionId);

    Task ClearQuestionsAsync(Guid sessionId);
}
