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
using BallastTest.Infrastructure.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BallastTest.Infrastructure.Tests.Persistence;

public class BallastRecordRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly BallastRecordRepository _repository;

    public BallastRecordRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new AppDbContext(options, new TestPublisher());
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();

        _repository = new BallastRecordRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsRecord()
    {
        var record = BallastRecord.Create(new ValueRange(-5, 10), new EmailAddress("test@example.com"), DateTimeOffset.UtcNow);
        await _repository.AddAsync(record);
        await _repository.SaveChangesAsync();

        var found = await _repository.GetByIdAsync(record.Id);

        found.Should().NotBeNull();
        found!.Id.Should().Be(record.Id);
        found.Range.LesserValue.Should().Be(-5);
    }

    [Fact]
    public async Task GetByIdAsync_NonExisting_ReturnsNull()
    {
        var found = await _repository.GetByIdAsync(new BallastRecordId(999));
        found.Should().BeNull();
    }

    [Fact]
    public async Task ListAsync_WithMultipleRecords_ReturnsAll()
    {
        var r1 = BallastRecord.Create(new ValueRange(-1, 1), null, DateTimeOffset.UtcNow);
        var r2 = BallastRecord.Create(new ValueRange(-2, 2), null, DateTimeOffset.UtcNow);
        await _repository.AddAsync(r1);
        await _repository.AddAsync(r2);
        await _repository.SaveChangesAsync();

        var list = await _repository.ListAsync();

        list.Should().HaveCount(2);
    }

    [Fact]
    public async Task DeleteAsync_RemovesRecord()
    {
        var record = BallastRecord.Create(new ValueRange(-5, 10), null, DateTimeOffset.UtcNow);
        await _repository.AddAsync(record);
        await _repository.SaveChangesAsync();

        await _repository.DeleteAsync(record);
        await _repository.SaveChangesAsync();

        var found = await _repository.GetByIdAsync(record.Id);
        found.Should().BeNull();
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
