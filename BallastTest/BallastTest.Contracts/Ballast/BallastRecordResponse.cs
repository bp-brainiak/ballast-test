namespace BallastTest.Contracts.Ballast;

public sealed record BallastRecordResponse(
    int Id,
    int LesserValue,
    int UpperValue,
    string? EmailAddress,
    DateTimeOffset RecordedAt);
