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

public class GetBallastRecordByIdTests
{
    private readonly IBallastRecordRepository _repository;
    private readonly GetBallastRecordByIdHandler _handler;

    public GetBallastRecordByIdTests()
    {
        _repository = Substitute.For<IBallastRecordRepository>();
        _handler = new GetBallastRecordByIdHandler(_repository);
    }

    [Fact]
    public async Task Handle_ExistingRecord_ReturnsDto()
    {
        var record = BallastRecord.Create(new ValueRange(-5, 10), null, DateTimeOffset.UtcNow);
        record.MarkCreated();
        _repository.GetByIdAsync(Arg.Any<BallastRecordId>(), Arg.Any<CancellationToken>())
            .Returns(record);

        var result = await _handler.Handle(new GetBallastRecordByIdQuery(record.Id.Value), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(record.Id.Value);
        result.Value.LesserValue.Should().Be(-5);
        result.Value.UpperValue.Should().Be(10);
    }

    [Fact]
    public async Task Handle_NonExistingRecord_ReturnsFailure()
    {
        _repository.GetByIdAsync(Arg.Any<BallastRecordId>(), Arg.Any<CancellationToken>())
            .Returns((BallastRecord?)null);

        var result = await _handler.Handle(new GetBallastRecordByIdQuery(999), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Record not found.");
    }
}
