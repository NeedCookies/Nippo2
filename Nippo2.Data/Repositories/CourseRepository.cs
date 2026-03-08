using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class CourseRepository : StandardRepository<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext db)
        : base(db) { }

    public async Task<IEnumerable<Course>> GetCoursesWithModulesAsync()
    {
        var courses = await _dbSet.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();

        var courseIds = courses.Select(c => c.Id).ToList();

        var learningModules = await _db
            .LearningModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive)
            .ToListAsync();
        Console.WriteLine(learningModules.Count);

        var testModules = await _db.TestModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive).ToListAsync();

        foreach (var course in courses)
        {
            LoadModulesIntoCourse(course, learningModules, testModules);
        }

        return courses;
    }

    public async Task<Course?> GetCourseWithModulesByIdAsync(Guid id)
    {
        var course = await _dbSet.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        if (course == null)
            return null;

        var learningModules = await _db.LearningModules.Where(m => m.CourseId == id && m.IsActive).ToListAsync();

        var testModules = await _db.TestModules.Where(m => m.CourseId == id && m.IsActive).ToListAsync();

        LoadModulesIntoCourse(course, learningModules, testModules);

        return course;
    }

    public async Task<IEnumerable<Course>> GetAuthorCoursesAsync(Guid authorId)
    {
        var courses = await _dbSet.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();

        var courseIds = courses.Select(c => c.Id).ToList();

        var learningModules = await _db
            .LearningModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive)
            .ToListAsync();

        var testModules = await _db.TestModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive).ToListAsync();

        foreach (var course in courses)
        {
            LoadModulesIntoCourse(course, learningModules, testModules);
        }

        Console.WriteLine(courses.Where(c => c.Modules.Count > 0).Count());

        return courses;
    }

    public override void Update(Course entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        base.Update(entity);
    }

    private static void LoadModulesIntoCourse(
        Course course,
        List<LearningModule> learningModules,
        List<TestModule> testModules
    )
    {
        var modules = new List<ModuleBase>();
        modules.AddRange(learningModules.Where(m => m.CourseId == course.Id).Cast<ModuleBase>());
        modules.AddRange(testModules.Where(m => m.CourseId == course.Id).Cast<ModuleBase>());

        course.LoadModules(modules);
    }
}
