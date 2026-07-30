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
using BallastTest.Application.Ballast.Commands;
using FluentAssertions;
using NSubstitute;

namespace BallastTest.Application.Tests.Ballast.Commands;

public class DeleteBallastRecordTests
{
    private readonly IBallastRecordRepository _repository;
    private readonly DeleteBallastRecordHandler _handler;

    public DeleteBallastRecordTests()
    {
        _repository = Substitute.For<IBallastRecordRepository>();
        _handler = new DeleteBallastRecordHandler(_repository);
    }

    [Fact]
    public async Task Handle_ExistingRecord_ReturnsSuccessAndDeletes()
    {
        var record = BallastRecord.Create(new ValueRange(-5, 10), null, DateTimeOffset.UtcNow);
        _repository.GetByIdAsync(Arg.Any<BallastRecordId>(), Arg.Any<CancellationToken>())
            .Returns(record);

        var command = new DeleteBallastRecordCommand(record.Id.Value);
        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _repository.Received(1).DeleteAsync(record, Arg.Any<CancellationToken>());
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingRecord_ReturnsFailure()
    {
        _repository.GetByIdAsync(Arg.Any<BallastRecordId>(), Arg.Any<CancellationToken>())
            .Returns((BallastRecord?)null);

        var command = new DeleteBallastRecordCommand(999);
        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Record not found.");
        await _repository.DidNotReceive().DeleteAsync(Arg.Any<BallastRecord>(), Arg.Any<CancellationToken>());
    }
}
