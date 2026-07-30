// (c) 2026 Ulises Ruz Puga
// This file is part of BallastTest.
// 
// BallastTest is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// BallastTest is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.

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
