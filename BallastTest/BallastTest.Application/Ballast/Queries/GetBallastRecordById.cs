using BallastTest.Application.Ballast.Dtos;
using BallastTest.Domain.Ballast;
using BallastTest.Domain.Common;
using MediatR;

namespace BallastTest.Application.Ballast.Queries;

public sealed record GetBallastRecordByIdQuery(int Id) : IRequest<Result<BallastRecordDto>>;

public sealed class GetBallastRecordByIdHandler(IBallastRecordRepository repository)
    : IRequestHandler<GetBallastRecordByIdQuery, Result<BallastRecordDto>>
{
    public async Task<Result<BallastRecordDto>> Handle(GetBallastRecordByIdQuery request, CancellationToken ct)
    {
        var id = new BallastRecordId(request.Id);
        var record = await repository.GetByIdAsync(id, ct);

        if (record is null)
            return Result<BallastRecordDto>.Failure("Record not found.");

        return Result<BallastRecordDto>.Success(Map(record));
    }

    private static BallastRecordDto Map(BallastRecord r)
    {
        return new BallastRecordDto(
            r.Id.Value,
            r.Range.LesserValue,
            r.Range.UpperValue,
            r.ContactEmail?.Value,
            r.RecordedAt);
    }
}
