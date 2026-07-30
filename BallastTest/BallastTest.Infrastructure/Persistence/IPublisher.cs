namespace BallastTest.Infrastructure.Persistence;

public interface IPublisher
{
    Task Publish(object domainEvent, CancellationToken ct);
}
