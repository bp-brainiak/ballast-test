using Xunit;
using BallastTest.Domain.Ballast;

using FluentAssertions;

namespace BallastTest.Domain.Tests.Ballast;

public class EmailAddressTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name+tag@domain.co.uk")]
    [InlineData("A@B.C")]
    public void Constructor_ValidEmail_ReturnsInstance(string value)
    {
        var email = new EmailAddress(value);
        email.Value.Should().Be(value.ToLowerInvariant());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("notanemail")]
    [InlineData("@domain.com")]
    [InlineData("user@")]
    public void Constructor_InvalidEmail_ThrowsArgumentException(string? value)
    {
        Action act = () => _ = new EmailAddress(value!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_DifferentCaseEmails_AreEqual()
    {
        var email1 = new EmailAddress("Test@Example.COM");
        var email2 = new EmailAddress("test@example.com");
        email1.Value.Should().Be(email2.Value);
    }
}
