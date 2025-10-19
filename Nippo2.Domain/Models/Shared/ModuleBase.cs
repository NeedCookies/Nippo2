namespace Nippo2.Domain.Models.CourseAggregate;

public class ModuleBase : BaseEntity
{
    public Guid CourseId { get; internal set; } // TODO че то надо придумать с сеттером - он не должен быть публичным.

    public string Name { get; protected set; } = null!;

    public ModuleType Type { get; protected set; }
}

public enum ModuleType
{
    Learning = 0,
    Testing = 1
}