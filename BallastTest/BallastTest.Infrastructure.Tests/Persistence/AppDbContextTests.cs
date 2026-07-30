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
