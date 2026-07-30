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

using System.Collections.Concurrent;
using BallastTest.Infrastructure.Persistence;

namespace BallastTest.IntegrationTests.Infrastructure;

public class DomainEventCollector : IPublisher
{
    private readonly ConcurrentBag<object> _events = new();

    public Task Publish(object domainEvent, CancellationToken ct)
    {
        _events.Add(domainEvent);
        return Task.CompletedTask;
    }

    public IReadOnlyCollection<object> GetEvents() => _events.ToList();

    public void Clear() => _events.Clear();
}
