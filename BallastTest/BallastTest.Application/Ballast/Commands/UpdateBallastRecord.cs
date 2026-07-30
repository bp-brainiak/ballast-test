using BallastTest.Domain.Ballast;
using BallastTest.Domain.Common;
using MediatR;

namespace BallastTest.Application.Ballast.Commands;

public sealed record UpdateBallastRecordCommand(
    int Id,
    int LesserValue,
    int UpperValue,
    string? EmailAddress) : IRequest<Result>;

public sealed class UpdateBallastRecordHandler(IBallastRecordRepository repository)
    : IRequestHandler<UpdateBallastRecordCommand, Result>
{
    public async Task<Result> Handle(UpdateBallastRecordCommand request, CancellationToken ct)
    {
        var record = await repository.GetByIdAsync(new BallastRecordId(request.Id), ct);
        if (record is null)
        {
            return Result.Failure("Record not found.");
        }

        EmailAddress? email = null;
        if (!string.IsNullOrWhiteSpace(request.EmailAddress))
        {
            try
            {
                email = new EmailAddress(request.EmailAddress);
            }
            catch (ArgumentException ex)
            {
                return Result.Failure($"Invalid email: {ex.Message}");
            }
        }

        ValueRange range;
        try
        {
            range = new ValueRange(request.LesserValue, request.UpperValue);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Result.Failure($"Invalid value range: {ex.Message}");
        }

        record.UpdateRange(range);
        record.UpdateEmail(email);

        await repository.SaveChangesAsync(ct);

        return Result.Success();
    }
}
