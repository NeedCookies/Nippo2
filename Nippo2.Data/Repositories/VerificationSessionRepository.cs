using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.VerificationSessionAggregate;

namespace Nippo2.Data.Repositories;

public class VerificationSessionRepository : StandardRepository<VerificationSession>, IVerificationSessionRepository
{
    public VerificationSessionRepository(AppDbContext db)
        : base(db) { }

    public async Task<VerificationSession?> GetByIdWithQuestionsAsync(Guid id)
    {
        var session = await _dbSet.FirstOrDefaultAsync(s => s.Id == id);

        if (session == null)
            return null;

        var questions = await _db.Set<GeneratedQuestion>()
            .Where(q => q.SessionId == id)
            .OrderBy(q => q.OrderNumber)
            .ToListAsync();

        session.GeneratedQuestions.Clear();
        session.GeneratedQuestions.AddRange(questions);

        return session;
    }

    public async Task<VerificationSession?> GetByAttemptIdAsync(Guid attemptId)
    {
        var session = await _dbSet.FirstOrDefaultAsync(s => s.QuestionAttemptId == attemptId);

        if (session == null)
            return null;

        var questions = await _db.Set<GeneratedQuestion>()
            .Where(q => q.SessionId == session.Id)
            .OrderBy(q => q.OrderNumber)
            .ToListAsync();

        session.GeneratedQuestions.Clear();
        session.GeneratedQuestions.AddRange(questions);

        return session;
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

    public async Task ClearQuestionsAsync(Guid sessionId)
    {
        var questions = await _db.Set<GeneratedQuestion>().Where(q => q.SessionId == sessionId).ToListAsync();

        _db.Set<GeneratedQuestion>().RemoveRange(questions);
        await _db.SaveChangesAsync();
    }
}
