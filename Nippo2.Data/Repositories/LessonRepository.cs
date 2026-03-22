using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class LessonRepository : StandardRepository<Lesson>
{
    public LessonRepository(AppDbContext db)
        : base(db) { }

    public override Task<Lesson> AddAsync(Lesson lesson)
    {
        throw new NotImplementedException("Use learning module repository for adding new lessons");
    }

    public override Task AddRangeAsync(IEnumerable<Lesson> lessons)
    {
        throw new NotImplementedException("Use learning module repository for adding new lessons");
    }
}
