using BallastTest.Application.Ballast.Dtos;
using BallastTest.Domain.Ballast;
using MediatR;

namespace BallastTest.Application.Ballast.Queries;

public sealed record ListBallastRecordsQuery : IRequest<IReadOnlyList<BallastRecordDto>>;

public sealed class ListBallastRecordsHandler(IBallastRecordRepository repository)
    : IRequestHandler<ListBallastRecordsQuery, IReadOnlyList<BallastRecordDto>>
{
    public async Task<IReadOnlyList<BallastRecordDto>> Handle(ListBallastRecordsQuery request, CancellationToken ct)
    {
        var records = await repository.ListAsync(ct);
        return records.Select(r => new BallastRecordDto(
            r.Id.Value,
            r.Range.LesserValue,
            r.Range.UpperValue,
            r.ContactEmail?.Value,
            r.RecordedAt)).ToList();
    }
}
