using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.VerificationSessionAggregate;

namespace Nippo2.Data.Repositories;

public class VerificationSessionRepository : StandardRepository<VerificationSession>, IVerificationSessionRepository
{
    public VerificationSessionRepository(AppDbContext db)
        : base(db) { }

    public async Task<VerificationSession?> GetByIdWithQuestionsAsync(Guid id)
    {
        return await _dbSet.Include(s => s.GeneratedQuestions).FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<VerificationSession?> GetByAttemptIdAsync(Guid attemptId)
    {
        return await _dbSet
            .Include(s => s.GeneratedQuestions)
            .FirstOrDefaultAsync(s => s.QuestionAttemptId == attemptId);
    }

    public async Task<IEnumerable<VerificationSession>> GetByAuthorIdAsync(Guid authorId)
    {
        return await _dbSet.Where(s => s.AuthorId == authorId).OrderByDescending(s => s.CreatedAt).ToListAsync();
    }

    public async Task AddQuestionsAsync(VerificationSession session, IEnumerable<GeneratedQuestion> questions)
    {
        foreach (var question in questions)
        {
            question.SetSessionId(session.Id);
            await _db.Set<GeneratedQuestion>().AddAsync(question);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<GeneratedQuestion>> GetQuestionsBySessionIdAsync(Guid sessionId)
    {
        return await _db.Set<GeneratedQuestion>()
            .Where(q => q.SessionId == sessionId)
            .OrderBy(q => q.OrderNumber)
            .ToListAsync();
    }
}
