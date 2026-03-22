using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class LearningModuleRepository : StandardRepository<LearningModule>, ILearningModuleRepository
{
    public LearningModuleRepository(AppDbContext db)
        : base(db) { }

    public async Task<IEnumerable<LearningModule>> GetByCourseIdAsync(Guid courseId)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);
        if (course == null)
            return Enumerable.Empty<LearningModule>();

        return course.Modules.OfType<LearningModule>().OrderBy(m => m.ModuleOrderNumber);
    }

    public async Task<LearningModule?> GetByIdWithLessonsAsync(Guid id) =>
        await _dbSet.Include(m => m.Course).Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

    public async Task<IEnumerable<LearningModule>> GetByCourseIdWithLessonsAsync(Guid courseId)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.IsActive);
        if (course == null)
            return Enumerable.Empty<LearningModule>();

        var modules = await _db.LearningModules.Where(m => m.CourseId == course.Id && m.IsActive).ToListAsync();

        return modules.OrderBy(m => m.ModuleOrderNumber);
    }

    public async Task<Lesson> AddLessonAsync(LearningModule module, Lesson lesson)
    {
        var newLesson = _db.Lessons.Add(lesson);

        // явно помечаем, что изменился порядок модулей у курса
        _db.Entry(module).Property<Dictionary<Guid, int>>("_innerItemsOrder").IsModified = true;

        await _db.SaveChangesAsync();
        return newLesson.Entity;
    }
}
