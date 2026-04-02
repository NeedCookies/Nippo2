using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class QuestionLessonSourceRepository : StandardRepository<QuestionLessonSource>, IQuestionLessonSourceRepository
{
    public QuestionLessonSourceRepository(AppDbContext db)
        : base(db) { }

    public async Task<IEnumerable<QuestionLessonSource>> GetByQuestionIdAsync(Guid questionId)
    {
        return await _dbSet.Where(s => s.QuestionId == questionId).Include(s => s.Lesson).ToListAsync();
    }

    public async Task<IEnumerable<Lesson>> GetLessonsByQuestionIdAsync(Guid questionId)
    {
        return await _dbSet.Where(s => s.QuestionId == questionId).Select(s => s.Lesson!).ToListAsync();
    }

    public async Task<IEnumerable<QuestionLessonSource>> GetByCourseIdAsync(Guid courseId)
    {
        return await _dbSet
            .Include(s => s.Question!)
                .ThenInclude(q => q!.TestModule)
            .Include(s => s.Lesson!)
            .Where(s => s.Question!.TestModule!.CourseId == courseId)
            .ToListAsync();
    }

    public async Task DeleteByQuestionIdAsync(Guid questionId)
    {
        var sources = await _dbSet.Where(s => s.QuestionId == questionId).ToListAsync();
        _dbSet.RemoveRange(sources);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(Guid questionId, Guid lessonId)
    {
        return await _dbSet.AnyAsync(s => s.QuestionId == questionId && s.LessonId == lessonId);
    }
}
