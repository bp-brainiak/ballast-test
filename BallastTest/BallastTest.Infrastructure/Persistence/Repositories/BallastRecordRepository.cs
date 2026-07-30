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

    public Task SaveChangesAsync(CancellationToken ct = default)
        => context.SaveChangesAsync(ct);
}
