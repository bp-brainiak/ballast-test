namespace BallastTest.Application.Ballast.Dtos;

public sealed record BallastRecordDto(
    int Id,
    int LesserValue,
    int UpperValue,
    string? EmailAddress,
    DateTimeOffset RecordedAt);
