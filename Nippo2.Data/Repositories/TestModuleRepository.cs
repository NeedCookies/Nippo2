using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class TestModuleRepository : StandardRepository<TestModule>, ITestModuleRepository
{
    public TestModuleRepository(AppDbContext db)
        : base(db) { }

    public async Task<IEnumerable<TestModule>> GetByCourseIdAsync(Guid courseId)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);
        if (course == null)
            return Enumerable.Empty<TestModule>();

        return course.Modules.OfType<TestModule>().OrderBy(m => m.ModuleOrderNumber);
    }

    public async Task<TestModule?> GetByIdWithQuestionsAsync(Guid id) =>
        await _dbSet
            .Include(m => m.Course)
            .Include(m => m.Questions)
            .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

    public async Task<IEnumerable<TestModule>> GetByCourseIdWithQuestionsAsync(Guid courseId)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);
        if (course == null)
            return Enumerable.Empty<TestModule>();

        var modules = await _db.TestModules.Where(m => m.CourseId == course.Id && m.IsActive).ToListAsync();

        return modules.OrderBy(m => m.ModuleOrderNumber);
    }

    public async Task<Question> AddQuestionAsync(TestModule module, Question question)
    {
        var newQuestion = _db.Questions.Add(question);

        // явно помечаем, что изменился порядок модулей у курса
        _db.Entry(module).Property<Dictionary<Guid, int>>("_innerItemsOrder").IsModified = true;

        await _db.SaveChangesAsync();
        return newQuestion.Entity;
    }
}
