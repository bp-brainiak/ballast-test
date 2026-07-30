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

namespace BallastTest.Domain.Ballast;

public sealed record ValueRange
{
    public int LesserValue { get; }
    public int UpperValue { get; }

    public ValueRange(int lesserValue, int upperValue)
    {
        if (lesserValue > 0)
            throw new ArgumentOutOfRangeException(nameof(lesserValue), "Lesser value must be zero or negative.");

        if (upperValue < 0)
            throw new ArgumentOutOfRangeException(nameof(upperValue), "Upper value must be zero or positive.");

        LesserValue = lesserValue;
        UpperValue = upperValue;
    }
}
