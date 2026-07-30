using Xunit;
using BallastTest.Domain.Common;

using FluentAssertions;

namespace BallastTest.Domain.Tests.Common;

public class ResultTests
{
    [Fact]
    public void Success_ReturnsIsSuccessTrue()
    {
        var result = Result.Success();
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeEmpty();
    }

    [Fact]
    public void Failure_ReturnsIsFailureTrue()
    {
        var result = Result.Failure("Something went wrong");
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Something went wrong");
    }

    [Fact]
    public void GenericSuccess_ReturnsValue()
    {
        var result = Result<int>.Success(42);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void GenericFailure_ReturnsDefaultValue()
    {
        var result = Result<int>.Failure("Error");
        result.IsSuccess.Should().BeFalse();
        result.Value.Should().Be(0);
    }
}
