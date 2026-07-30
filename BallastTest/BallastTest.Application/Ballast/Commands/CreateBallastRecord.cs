using BallastTest.Domain.Ballast;
using BallastTest.Domain.Common;
using MediatR;

namespace BallastTest.Application.Ballast.Commands;

public sealed record CreateBallastRecordCommand(
    int LesserValue,
    int UpperValue,
    string? EmailAddress) : IRequest<Result<int>>;

public sealed class CreateBallastRecordHandler(IBallastRecordRepository repository)
    : IRequestHandler<CreateBallastRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBallastRecordCommand request, CancellationToken ct)
    {
        EmailAddress? email = null;
        if (!string.IsNullOrWhiteSpace(request.EmailAddress))
        {
            try
            {
                email = new EmailAddress(request.EmailAddress);
            }
            catch (ArgumentException ex)
            {
                return Result<int>.Failure($"Invalid email: {ex.Message}");
            }
        }

        ValueRange range;
        try
        {
            range = new ValueRange(request.LesserValue, request.UpperValue);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Result<int>.Failure($"Invalid value range: {ex.Message}");
        }

        var record = BallastRecord.Create(range, email, DateTimeOffset.UtcNow);

        await repository.AddAsync(record, ct);
        await repository.SaveChangesAsync(ct);

        return Result<int>.Success(record.Id.Value);
    }
}
