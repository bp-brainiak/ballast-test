using System.Collections.Concurrent;
using BallastTest.Infrastructure.Persistence;

namespace BallastTest.IntegrationTests.Infrastructure;

public class DomainEventCollector : IPublisher
{
    private readonly ConcurrentBag<object> _events = new();

    public Task Publish(object domainEvent, CancellationToken ct)
    {
        _events.Add(domainEvent);
        return Task.CompletedTask;
    }

    public IReadOnlyCollection<object> GetEvents() => _events.ToList();

    public void Clear() => _events.Clear();
}
