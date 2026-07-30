using BallastTest.Domain.Ballast.Events;
using BallastTest.Domain.Common;

namespace BallastTest.Domain.Ballast;

public sealed class BallastRecord : AggregateRoot
{
    private BallastRecord() { }

    public BallastRecordId Id { get; private set; }
    public ValueRange Range { get; private set; } = null!;
    public EmailAddress? ContactEmail { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }

    public static BallastRecord Create(
        ValueRange range,
        EmailAddress? contactEmail,
        DateTimeOffset now)
    {
        var record = new BallastRecord
        {
            Range = range,
            ContactEmail = contactEmail,
            RecordedAt = now
        };

        return record;
    }

    public void MarkCreated()
    {
        RaiseDomainEvent(new BallastRecordCreated(Id.Value, ContactEmail, RecordedAt));
    }

    public Result UpdateRange(ValueRange range)
    {
        Range = range;
        return Result.Success();
    }

    public Result UpdateEmail(EmailAddress? email)
    {
        ContactEmail = email;
        return Result.Success();
    }
}
