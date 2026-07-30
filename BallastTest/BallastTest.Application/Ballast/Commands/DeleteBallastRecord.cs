using BallastTest.Domain.Ballast;
using BallastTest.Domain.Common;
using MediatR;

namespace BallastTest.Application.Ballast.Commands;

public sealed record DeleteBallastRecordCommand(int Id) : IRequest<Result>;

public sealed class DeleteBallastRecordHandler(IBallastRecordRepository repository)
    : IRequestHandler<DeleteBallastRecordCommand, Result>
{
    public async Task<Result> Handle(DeleteBallastRecordCommand request, CancellationToken ct)
    {
        var record = await repository.GetByIdAsync(new BallastRecordId(request.Id), ct);
        if (record is null)
        {
            return Result.Failure("Record not found.");
        }

        await repository.DeleteAsync(record, ct);
        await repository.SaveChangesAsync(ct);

        return Result.Success();
    }
}
