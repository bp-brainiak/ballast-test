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

namespace BallastTest.Domain.Ballast;

public interface IBallastRecordRepository
{
    Task<BallastRecord?> GetByIdAsync(BallastRecordId id, CancellationToken ct = default);
    Task<IReadOnlyList<BallastRecord>> ListAsync(CancellationToken ct = default);
    Task AddAsync(BallastRecord record, CancellationToken ct = default);
    Task DeleteAsync(BallastRecord record, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
