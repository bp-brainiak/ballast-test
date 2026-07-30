namespace BallastTest.Domain.Ballast;

public interface IBallastRecordRepository
{
    Task<BallastRecord?> GetByIdAsync(BallastRecordId id, CancellationToken ct = default);
    Task<IReadOnlyList<BallastRecord>> ListAsync(CancellationToken ct = default);
    Task AddAsync(BallastRecord record, CancellationToken ct = default);
    Task DeleteAsync(BallastRecord record, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
