namespace BallastTest.Domain.Ballast;

public readonly record struct BallastRecordId(int Value)
{
    public override string ToString() => Value.ToString();
}
