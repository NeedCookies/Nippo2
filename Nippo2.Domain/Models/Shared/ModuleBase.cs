namespace Nippo2.Domain.Models.CourseAggregate;

public abstract class ModuleBase : BaseEntity
{
    public ModuleBase(Course course)
        : base()
    {
        CourseId = course.Id;
        Course = course;
        _innerItemsOrder = new();
    }

    // Protected constructor for Ef Core
    protected ModuleBase()
        : base() { }

    public Guid CourseId { get; internal set; } // TODO че то надо придумать с сеттером - он не должен быть публичным.

    public Course Course { get; private set; } = null!;

    public string Name { get; protected set; } = null!;

    public ModuleType Type { get; protected set; }

    public int ModuleOrderNumber => Course.GetModuleOrder(this.Id);

    protected Dictionary<Guid, int> _innerItemsOrder { get; set; } = null!;

    public int? GetItemOrderNumber(Guid itemId) => _innerItemsOrder.TryGetValue(itemId, out var num) ? num : null;
}

public enum ModuleType
{
    Learning = 0,
    Testing = 1,
}
