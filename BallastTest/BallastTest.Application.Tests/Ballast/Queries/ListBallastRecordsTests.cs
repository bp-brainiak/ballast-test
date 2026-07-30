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
using BallastTest.Domain.Common;

using BallastTest.Application.Ballast.Queries;
using FluentAssertions;
using NSubstitute;

namespace BallastTest.Application.Tests.Ballast.Queries;

public class ListBallastRecordsTests
{
    private readonly IBallastRecordRepository _repository;
    private readonly ListBallastRecordsHandler _handler;

    public ListBallastRecordsTests()
    {
        _repository = Substitute.For<IBallastRecordRepository>();
        _handler = new ListBallastRecordsHandler(_repository);
    }

    [Fact]
    public async Task Handle_NoRecords_ReturnsEmptyList()
    {
        _repository.ListAsync(Arg.Any<CancellationToken>()).Returns([]);

        var result = await _handler.Handle(new ListBallastRecordsQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithRecords_ReturnsMappedDtos()
    {
        var records = new List<BallastRecord>
        {
            BallastRecord.Create(new ValueRange(-5, 10), new EmailAddress("a@b.com"), DateTimeOffset.UtcNow),
            BallastRecord.Create(new ValueRange(0, 50), null, DateTimeOffset.UtcNow)
        };
        _repository.ListAsync(Arg.Any<CancellationToken>()).Returns(records);

        var result = await _handler.Handle(new ListBallastRecordsQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.First().EmailAddress.Should().Be("a@b.com");
        result.Last().EmailAddress.Should().BeNull();
    }
}
