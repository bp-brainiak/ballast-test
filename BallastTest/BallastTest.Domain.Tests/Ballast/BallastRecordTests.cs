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

using Xunit;
using BallastTest.Domain.Ballast;
using BallastTest.Domain.Ballast.Events;
using FluentAssertions;

namespace BallastTest.Domain.Tests.Ballast;

public class BallastRecordTests
{
    [Fact]
    public void Create_WithValidRange_SetsProperties()
    {
        var range = new ValueRange(-5, 10);
        var email = new EmailAddress("test@example.com");
        var now = DateTimeOffset.UtcNow;

        var record = BallastRecord.Create(range, email, now);

        record.Range.Should().Be(range);
        record.ContactEmail.Should().Be(email);
        record.RecordedAt.Should().Be(now);
    }

    [Fact]
    public void Create_WithNullEmail_AcceptsNullEmail()
    {
        var range = new ValueRange(0, 0);
        var now = DateTimeOffset.UtcNow;

        var record = BallastRecord.Create(range, null, now);

        record.ContactEmail.Should().BeNull();
    }

    [Fact]
    public void Create_DoesNotRaiseDomainEvent()
    {
        var range = new ValueRange(0, 0);
        var now = DateTimeOffset.UtcNow;

        var record = BallastRecord.Create(range, null, now);

        record.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void MarkCreated_RaisesBallastRecordCreatedEvent()
    {
        var range = new ValueRange(0, 0);
        var email = new EmailAddress("test@example.com");
        var now = DateTimeOffset.UtcNow;

        var record = BallastRecord.Create(range, email, now);
        record.MarkCreated();

        record.DomainEvents.Should().HaveCount(1);
        var evt = record.DomainEvents.First() as BallastRecordCreated;
        evt.Should().NotBeNull();
        evt!.EmailAddress.Should().Be(email);
        evt.RecordedAt.Should().Be(now);
    }
}
