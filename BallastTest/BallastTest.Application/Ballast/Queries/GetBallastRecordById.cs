// (c) 2026 Ulises Ruz Puga
// This file is part of BallastTest.
// 
// BallastTest is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// BallastTest is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.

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
