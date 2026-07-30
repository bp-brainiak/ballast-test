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
