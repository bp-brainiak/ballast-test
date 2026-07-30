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
