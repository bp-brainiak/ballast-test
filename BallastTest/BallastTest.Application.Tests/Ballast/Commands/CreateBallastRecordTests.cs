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

public class CreateBallastRecordTests
{
    private readonly IBallastRecordRepository _repository;
    private readonly CreateBallastRecordHandler _handler;

    public CreateBallastRecordTests()
    {
        _repository = Substitute.For<IBallastRecordRepository>();
        _handler = new CreateBallastRecordHandler(_repository);
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsSuccessWithId()
    {
        var command = new CreateBallastRecordCommand(-5, 10, "test@example.com");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _repository.Received(1).AddAsync(Arg.Any<BallastRecord>(), Arg.Any<CancellationToken>());
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NullEmail_ReturnsSuccess()
    {
        var command = new CreateBallastRecordCommand(0, 0, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_InvalidEmail_ReturnsFailure()
    {
        var command = new CreateBallastRecordCommand(0, 0, "not-an-email");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Invalid email");
        await _repository.DidNotReceive().AddAsync(Arg.Any<BallastRecord>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InvalidLesserValue_ReturnsFailure()
    {
        var command = new CreateBallastRecordCommand(1, 0, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_InvalidUpperValue_ReturnsFailure()
    {
        var command = new CreateBallastRecordCommand(0, -1, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
    }
}
