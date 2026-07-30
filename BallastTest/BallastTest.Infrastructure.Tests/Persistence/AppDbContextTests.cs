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

using Xunit;
using BallastTest.Domain.Ballast;
using BallastTest.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BallastTest.Infrastructure.Tests.Persistence;

public class AppDbContextTests : IDisposable
{
    private readonly AppDbContext _context;

    public AppDbContextTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new AppDbContext(options, new TestPublisher());
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task SaveChangesAsync_WithAddedRecord_GeneratesId()
    {
        var record = BallastRecord.Create(new ValueRange(0, 0), null, DateTimeOffset.UtcNow);
        await _context.BallastRecords.AddAsync(record);
        await _context.SaveChangesAsync();

        record.Id.Value.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task SaveChangesAsync_ClearsDomainEvents()
    {
        var record = BallastRecord.Create(new ValueRange(0, 0), null, DateTimeOffset.UtcNow);
        record.MarkCreated();
        await _context.BallastRecords.AddAsync(record);
        await _context.SaveChangesAsync();

        record.DomainEvents.Should().BeEmpty();
    }

    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    private class TestPublisher : IPublisher
    {
        public Task Publish(object domainEvent, CancellationToken ct) => Task.CompletedTask;
    }
}
