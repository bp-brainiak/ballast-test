namespace BallastTest.Domain.Common;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
