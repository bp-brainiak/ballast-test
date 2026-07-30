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
