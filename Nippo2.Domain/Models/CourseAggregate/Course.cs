namespace Nippo2.Domain.Models.CourseAggregate;

public class Course : BaseEntity
{
    public string Name { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public List<ModuleBase> Modules { get; private set; } = [];
    private List<Guid> _moduleSequenceNumbers;
    public List<Guid> ModuleSequnceNumbers => _moduleSequenceNumbers;

    public Course() : base()
    {
        _moduleSequenceNumbers = new();
    }

    public Course(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new NullReferenceException("Course name is empty");
        if (string.IsNullOrWhiteSpace(description))
            throw new NullReferenceException("Course description is empty");

        Name = name;
        Description = description;

        _moduleSequenceNumbers = new();
    }

    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new NullReferenceException("Course name is empty");
        Name = newName;
    }

    public void ChangeDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
            throw new NullReferenceException("Course name is empty");
        Description = newDescription;
    }

    public void UpModuleNumber(ModuleBase module)
    {
        var changingModuleIndex = _moduleSequenceNumbers.FindIndex(mId => mId == module.Id);
        if (changingModuleIndex == -1)
            throw new ArgumentException($"No module with name {module.Name} was found in course");

        // If module already last - we do nohting.
        if (changingModuleIndex == _moduleSequenceNumbers.Count - 1)
            return;

        var nextModuleId = _moduleSequenceNumbers[changingModuleIndex + 1];

        _moduleSequenceNumbers[changingModuleIndex + 1] = module.Id;
        _moduleSequenceNumbers[changingModuleIndex] = nextModuleId;
    }

    public void DownModuleNumber(ModuleBase module)
    {
        var changingModuleIndex = _moduleSequenceNumbers.FindIndex(mId => mId == module.Id);
        if (changingModuleIndex == -1)
            throw new ArgumentException($"No module with name {module.Name} was found in course");

        // If module already first - we do nothing.
        if (changingModuleIndex == 0)
            return;

        var prevModuleId = _moduleSequenceNumbers[changingModuleIndex - 1];

        _moduleSequenceNumbers[changingModuleIndex - 1] = module.Id;
        _moduleSequenceNumbers[changingModuleIndex] = prevModuleId;
    }

    public void AddModuleToCourse(ModuleBase module)
    {
        if (_moduleSequenceNumbers.FindIndex(mId => mId == module.Id) != -1)
            throw new ArgumentException($"Module {module.Name} already in course");

        if (_moduleSequenceNumbers.Contains(module.Id))
            return;

        _moduleSequenceNumbers.Add(module.Id);
        Modules.Add(module);
        module.CourseId = Id;
    }
}