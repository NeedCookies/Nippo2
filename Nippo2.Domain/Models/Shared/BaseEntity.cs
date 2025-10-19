namespace Nippo2.Domain.Models.CourseAggregate;

public class BaseEntity
{
    public Guid Id { get; }

    public BaseEntity()
    {
        Id = Guid.NewGuid();
    }
}