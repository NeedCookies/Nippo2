using Nippo2.Domain.Models.Shared;

namespace Nippo2.Domain.Models.CourseAggregate;

public abstract class BaseEntity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public BaseEntity()
    {
        Id = Guid.NewGuid();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void Remove()
    {
        IsActive = false;
    }

    public void Restore()
    {
        IsActive = true;
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
