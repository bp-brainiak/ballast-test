using MediatR;

namespace BallastTest.Infrastructure.Persistence;

public sealed class DomainEventPublisher(IMediator mediator) : IPublisher
{
    public async Task Publish(object domainEvent, CancellationToken ct)
    {
        if (domainEvent is INotification notification)
            await mediator.Publish(notification, ct);
    }
}
