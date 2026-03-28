using Microsoft.EntityFrameworkCore;
using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class CourseRepository : StandardRepository<Course>, ICourseRepository
{
    private readonly ILearningModuleRepository _learningModuleRepository;
    private readonly ITestModuleRepository _testModuleRepository;

    public CourseRepository(
        AppDbContext db,
        ILearningModuleRepository learningModuleRepository,
        ITestModuleRepository testModuleRepository
    )
        : base(db)
    {
        _learningModuleRepository = learningModuleRepository;
        _testModuleRepository = testModuleRepository;
    }

    public async Task<IEnumerable<Course>> GetCoursesWithModulesAsync(
        int page = 1,
        int pageSize = 20,
        string? search = null
    )
    {
        var query = _dbSet.Where(c => c.IsActive && c.IsPublished);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Name.Contains(search) || c.Description.Contains(search));
        }

        var courses = await query.OrderBy(c => c.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        if (courses.Count == 0)
            return courses;

        var courseIds = courses.Select(c => c.Id).ToList();

        var learningModules = await _db
            .LearningModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive)
            .ToListAsync();

        var testModules = await _db.TestModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive).ToListAsync();

        foreach (var course in courses)
        {
            LoadModulesIntoCourse(course, learningModules, testModules);
        }

        return courses;
    }

    public async Task<int> GetCoursesCountAsync(string? search = null)
    {
        var query = _dbSet.Where(c => c.IsActive && c.IsPublished);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Name.Contains(search) || c.Description.Contains(search));
        }

        return await query.CountAsync();
    }

    public async Task<IEnumerable<Course>> GetPublishedCoursesAsync(
        int page = 1,
        int pageSize = 20,
        string? search = null
    )
    {
        var query = _dbSet.Where(c => c.IsActive && c.IsPublished);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Name.Contains(search) || c.Description.Contains(search));
        }

        var courses = await query.OrderBy(c => c.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        if (courses.Count == 0)
            return courses;

        var courseIds = courses.Select(c => c.Id).ToList();

        var learningModules = await _db
            .LearningModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive)
            .ToListAsync();

        var testModules = await _db.TestModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive).ToListAsync();

        foreach (var course in courses)
        {
            LoadModulesIntoCourse(course, learningModules, testModules);
        }

        return courses;
    }

    public async Task<int> GetPublishedCoursesCountAsync(string? search = null)
    {
        var query = _dbSet.Where(c => c.IsActive && c.IsPublished);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Name.Contains(search) || c.Description.Contains(search));
        }

        return await query.CountAsync();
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

    public async Task<Course?> GetCourseWithModulesByIdWithLessonsAsync(Guid id)
    {
        var course = await _dbSet.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        if (course == null)
            return null;

        var learningModules = await _db.LearningModules
            .Include(m => m.Lessons)
            .Where(m => m.CourseId == id && m.IsActive)
            .ToListAsync();

        var testModules = await _db.TestModules
            .Include(m => m.Questions)
            .Where(m => m.CourseId == id && m.IsActive)
            .ToListAsync();

        LoadModulesIntoCourse(course, learningModules, testModules);

        return course;
    }

    public async Task<IEnumerable<Course>> GetAuthorCoursesAsync(Guid authorId)
    {
        var courses = await _dbSet.Where(c => c.IsActive && c.AuthorId == authorId).OrderBy(c => c.Name).ToListAsync();

        var courseIds = courses.Select(c => c.Id).ToList();

        var learningModules = await _db
            .LearningModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive)
            .ToListAsync();

        var testModules = await _db.TestModules.Where(m => courseIds.Contains(m.CourseId) && m.IsActive).ToListAsync();

        foreach (var course in courses)
        {
            LoadModulesIntoCourse(course, learningModules, testModules);
        }

        return courses;
    }

    public async Task<Course?> GetCourseWithModulesByIdAsync(Guid id, Guid authorId)
    {
        var course = await _dbSet.FirstOrDefaultAsync(c => c.Id == id && c.IsActive && c.AuthorId == authorId);

        if (course == null)
            return null;

        var learningModules = await _db.LearningModules.Where(m => m.CourseId == id && m.IsActive).ToListAsync();

        var testModules = await _db.TestModules.Where(m => m.CourseId == id && m.IsActive).ToListAsync();

        LoadModulesIntoCourse(course, learningModules, testModules);

        return course;
    }

    public async Task<Course?> GetCourseWithModulesByIdForEditAsync(Guid id, Guid authorId)
    {
        var course = await _dbSet.FirstOrDefaultAsync(c => c.Id == id && c.IsActive && c.AuthorId == authorId);

        if (course == null)
            return null;

        var learningModules = await _db
            .LearningModules.Where(m => m.CourseId == id && m.IsActive)
            .Include(m => m.Lessons)
            .ToListAsync();

        var testModules = await _db
            .TestModules.Where(m => m.CourseId == id && m.IsActive)
            .Include(m => m.Questions)
            .ToListAsync();

        LoadModulesIntoCourse(course, learningModules, testModules);

        return course;
    }

    // LearningModule методы
    public async Task<LearningModule> AddLearningModuleAsync(Course course, LearningModule module)
    {
        var newModule = _db.LearningModules.Add(module);

        // явно помечаем, что изменился порядок модулей у курса
        _db.Entry(course).Property<Dictionary<Guid, int>>("_modulesOrder").IsModified = true;

        await _db.SaveChangesAsync();

        return newModule.Entity;
    }

    public async Task<IEnumerable<LearningModule>> GetLearningModulesByCourseIdAsync(Guid courseId) =>
        await _learningModuleRepository.GetByCourseIdAsync(courseId);

    public async Task<LearningModule?> GetLearningModuleByIdWithLessonsAsync(Guid id) =>
        await _learningModuleRepository.GetByIdWithLessonsAsync(id);

    public async Task<IEnumerable<LearningModule>> GetLearningModulesByCourseIdWithLessonsAsync(Guid courseId) =>
        await _learningModuleRepository.GetByCourseIdWithLessonsAsync(courseId);

    // TestModule методы
    public async Task<TestModule> AddTestModuleAsync(Course course, TestModule module)
    {
        var newModule = _db.TestModules.Add(module);

        // явно помечаем, что изменился порядок модулей у курса
        _db.Entry(course).Property<Dictionary<Guid, int>>("_modulesOrder").IsModified = true;

        await _db.SaveChangesAsync();

        return newModule.Entity;
    }

    public async Task<IEnumerable<TestModule>> GetTestModulesByCourseIdAsync(Guid courseId) =>
        await _testModuleRepository.GetByCourseIdAsync(courseId);

    public async Task<TestModule?> GetTestModuleByIdWithQuestionsAsync(Guid id) =>
        await _testModuleRepository.GetByIdWithQuestionsAsync(id);

    public async Task<IEnumerable<TestModule>> GetTestModulesByCourseIdWithQuestionsAsync(Guid courseId) =>
        await _testModuleRepository.GetByCourseIdWithQuestionsAsync(courseId);

    public override async Task<Course> UpdateAsync(Course entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(entity);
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
