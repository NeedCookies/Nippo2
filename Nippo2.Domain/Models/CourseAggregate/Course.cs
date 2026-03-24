using Nippo2.Domain.Models.User;

namespace Nippo2.Domain.Models.CourseAggregate;

public class Course : BaseEntity
{
    public Course(string name, string description, Guid authorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        Name = name;
        Description = description;
        AuthorId = authorId;

        _modulesOrder = new();
    }

    protected Course()
        : base() { }

    public string Name { get; set; } = null!;

    public string Description { get; private set; } = null!;

    public Guid AuthorId { get; private set; }

    public AppUser Author { get; private set; } = null!;

    public bool IsPublished { get; private set; }

    public IReadOnlyCollection<ModuleBase> Modules => _modules.OrderBy(c => _modulesOrder[c.Id]).ToList();

    private List<ModuleBase> _modules { get; set; } = [];

    private Dictionary<Guid, int> _modulesOrder { get; set; } = null!;

    /// <summary>
    /// Gets module order by its id.
    /// </summary>
    /// <param name="id">Id of the module.</param>
    /// <returns>Module order number if module exists, otherwise -1.</returns>
    public int GetModuleOrder(Guid id) => _modulesOrder.TryGetValue(id, out var num) ? num : -1;

    // TODO А может просто в property
    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentNullException(newName);
        Name = newName;
    }

    public void ChangeDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
            throw new ArgumentNullException(newDescription);
        Description = newDescription;
    }

    // public void UpModuleNumber(ModuleBase module)
    // {
    //     var changingModuleIndex = _modulesOrder.TryGetValue(mId => mId == module.Id);
    //     if (changingModuleIndex == -1)
    //         throw new ArgumentException($"No module with name {module.Name} was found in course");

    //     // If module already last - we do nohting.
    //     if (changingModuleIndex == _modulesOrder.Count - 1)
    //         return;

    //     var nextModuleId = _modulesOrder[changingModuleIndex + 1];

    //     _modulesOrder[changingModuleIndex + 1] = module.Id;
    //     _modulesOrder[changingModuleIndex] = nextModuleId;
    // }

    // TODO
    // public void ReorderModule(Guid moduleId, int newPosition)
    // {
    //     if (newPosition < 0 || newPosition >= _modules.Count)
    //         throw new ArgumentOutOfRangeException(nameof(newPosition));

    //     var module = _modules.FirstOrDefault(m => m.Id == moduleId);
    //     if (module == null) throw new ArgumentException("Module not found");

    //     var oldPosition = _moduleOrder[moduleId];
    //     if (oldPosition == newPosition) return;

    //     // Обновляем порядок других модулей
    //     if (newPosition > oldPosition)
    //     {
    //         for (int i = oldPosition + 1; i <= newPosition; i++)
    //         {
    //             var otherModule = _modules.First(m => _moduleOrder[m.Id] == i);
    //             _moduleOrder[otherModule.Id]--;
    //         }
    //     }
    //     else
    //     {
    //         for (int i = newPosition; i < oldPosition; i++)
    //         {
    //             var otherModule = _modules.First(m => _moduleOrder[m.Id] == i);
    //             _moduleOrder[otherModule.Id]++;
    //         }
    //     }

    //     _moduleOrder[moduleId] = newPosition;
    // }

    // public void DownModuleNumber(ModuleBase module)
    // {
    //     var changingModuleIndex = _modulesOrder.FindIndex(mId => mId == module.Id);
    //     if (changingModuleIndex == -1)
    //         throw new ArgumentException($"No module with name {module.Name} was found in course");

    //     // If module already first - we do nothing.
    //     if (changingModuleIndex == 0)
    //         return;

    //     var prevModuleId = _modulesOrder[changingModuleIndex - 1];

    //     _modulesOrder[changingModuleIndex - 1] = module.Id;
    //     _modulesOrder[changingModuleIndex] = prevModuleId;
    // }

    public void AddModuleToCourse(ModuleBase module)
    {
        if (_modulesOrder.TryGetValue(module.Id, out var _))
            throw new ArgumentException($"Module {module.Name} already in course");

        _modulesOrder.Add(module.Id, _modules.Count);
        _modules.Add(module);
        module.CourseId = Id;
    }

    /// <summary>
    /// Checks if the specified user is the author of this course.
    /// </summary>
    /// <param name="userId">User ID to check.</param>
    /// <returns>True if user is the author, false otherwise.</returns>
    public bool IsAuthor(Guid userId) => AuthorId == userId;

    /// <summary>
    /// Publishes the course, making it visible to all users.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if course is not active.</exception>
    public void Publish()
    {
        if (!IsActive)
            throw new InvalidOperationException("Нельзя опубликовать удалённый курс");
        IsPublished = true;
    }

    /// <summary>
    /// Unpublishes the course, hiding it from public view.
    /// </summary>
    public void Unpublish()
    {
        IsPublished = false;
    }

    /// <summary>
    /// Internal method for loading modules from repository.
    /// Only accessible within the same assembly or assemblies with InternalsVisibleTo.
    /// </summary>
    /// <param name="modules">Course modules from store.</param>
    internal void LoadModules(IEnumerable<ModuleBase> modules)
    {
        var modulesList = modules.ToList();
        _modules = modulesList;
        _modulesOrder = modulesList.Select((m, index) => new KeyValuePair<Guid, int>(m.Id, index)).ToDictionary();
    }
}
