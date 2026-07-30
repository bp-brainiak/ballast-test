namespace BallastTest.Contracts.Ballast;

public sealed record CreateBallastRecordRequest(
    int LesserValue,
    int UpperValue,
    string? EmailAddress);
