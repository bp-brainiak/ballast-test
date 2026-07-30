using BallastTest.Domain.Common;

namespace BallastTest.Domain.Ballast.Events;

public sealed record BallastRecordCreated(
    int RecordId,
    EmailAddress? EmailAddress,
    DateTimeOffset RecordedAt) : IDomainEvent
{
    public DateTimeOffset OccurredAt => RecordedAt;
}
