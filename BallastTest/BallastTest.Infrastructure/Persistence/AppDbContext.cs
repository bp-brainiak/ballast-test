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
using Microsoft.EntityFrameworkCore;

namespace BallastTest.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    private readonly IPublisher _publisher = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public AppDbContext(DbContextOptions<AppDbContext> options, IPublisher publisher) : base(options)
    {
        _publisher = publisher;
    }

    public DbSet<BallastRecord> BallastRecords => Set<BallastRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // Capture newly added BallastRecords before save so we can raise events with real IDs after
        var addedBallastRecords = ChangeTracker.Entries<BallastRecord>()
            .Where(e => e.State == EntityState.Added)
            .Select(e => e.Entity)
            .ToList();

        // Save so SQL Server assigns identity values
        var result = await base.SaveChangesAsync(ct);

        // Now IDs are populated — raise creation events with the real generated IDs
        foreach (var record in addedBallastRecords)
        {
            record.MarkCreated();
        }

        // Collect ALL aggregates with events (post-save creation events + any pre-save events from other aggregates)
        var aggregates = ChangeTracker.Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var events = aggregates.SelectMany(a => a.DomainEvents).ToList();

        foreach (var @event in events)
            await _publisher.Publish(@event, ct);

        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();

        return result;
    }
}
