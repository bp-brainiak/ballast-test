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

public class ValueRangeTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(-5, 0)]
    [InlineData(-100, 0)]
    [InlineData(0, 10)]
    [InlineData(0, 100)]
    [InlineData(-10, 50)]
    public void Constructor_ValidValues_ReturnsInstance(int lesser, int upper)
    {
        var range = new ValueRange(lesser, upper);
        range.LesserValue.Should().Be(lesser);
        range.UpperValue.Should().Be(upper);
    }

    [Theory]
    [InlineData(1, 0)]      // lesser positive
    [InlineData(10, 5)]     // lesser positive
    [InlineData(0, -1)]     // upper negative
    [InlineData(-5, -10)]   // upper negative
    public void Constructor_InvalidValues_ThrowsArgumentOutOfRangeException(int lesser, int upper)
    {
        Action act = () => _ = new ValueRange(lesser, upper);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Constructor_NegativeLesserValue_ThrowsArgumentOutOfRangeException()
    {
        Action act = () => _ = new ValueRange(-5, -1);
        act.Should().Throw<ArgumentOutOfRangeException>()
            .Which.ParamName.Should().Be("upperValue");
    }

    [Fact]
    public void Constructor_PositiveLesserValue_ThrowsArgumentOutOfRangeException()
    {
        Action act = () => _ = new ValueRange(1, 0);
        act.Should().Throw<ArgumentOutOfRangeException>()
            .Which.ParamName.Should().Be("lesserValue");
    }
}
