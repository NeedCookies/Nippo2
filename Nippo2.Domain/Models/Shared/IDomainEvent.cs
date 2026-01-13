namespace Nippo2.Domain.Models.Shared;

public interface IDomainEvent
{
    DateTime OccuredOn { get; }
}
