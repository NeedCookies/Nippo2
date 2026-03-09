using Nippo2.Domain.Models.CourseAggregate;

namespace Nippo2.Data.Repositories;

public class QuestionRepository : StandardRepository<Question>
{
    public QuestionRepository(AppDbContext db)
        : base(db) { }

    public override Task<Question> AddAsync(Question question)
    {
        throw new NotImplementedException("Use test module repository for adding new questions");
    }

    public override Task AddRangeAsync(IEnumerable<Question> questions)
    {
        throw new NotImplementedException("Use test module repository for adding new questions");
    }
}
