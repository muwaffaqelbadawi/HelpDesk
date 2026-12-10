namespace HelpDesk.Shared.Interfaces;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
