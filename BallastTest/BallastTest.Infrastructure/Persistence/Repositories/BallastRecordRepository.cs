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
using Microsoft.EntityFrameworkCore;

namespace BallastTest.Infrastructure.Persistence.Repositories;

public sealed class BallastRecordRepository(AppDbContext context) : IBallastRecordRepository
{
    public Task<BallastRecord?> GetByIdAsync(BallastRecordId id, CancellationToken ct = default)
        => context.BallastRecords.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<BallastRecord>> ListAsync(CancellationToken ct = default)
        => await context.BallastRecords.ToListAsync(ct);

    public async Task AddAsync(BallastRecord record, CancellationToken ct = default)
        => await context.BallastRecords.AddAsync(record, ct);

    public Task DeleteAsync(BallastRecord record, CancellationToken ct = default)
    {
        context.BallastRecords.Remove(record);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
        => context.SaveChangesAsync(ct);
}
