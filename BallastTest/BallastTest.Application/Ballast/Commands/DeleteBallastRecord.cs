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
