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
