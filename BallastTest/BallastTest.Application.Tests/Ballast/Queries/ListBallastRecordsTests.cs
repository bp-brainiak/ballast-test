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
