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
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Text.Json;
using BallastTest.Contracts.Ballast;
using BallastTest.Domain.Ballast;
using BallastTest.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BallastTest.ApiService.Tests.Endpoints;

public class BallastEndpointsTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly SqliteConnection _connection;

    public BallastEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var dbDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (dbDescriptor != null)
                    services.Remove(dbDescriptor);

                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlite(_connection));

                services.AddScoped<BallastTest.Domain.Ballast.IBallastRecordRepository,
                    BallastTest.Infrastructure.Persistence.Repositories.BallastRecordRepository>();
                services.AddScoped<BallastTest.Infrastructure.Persistence.IPublisher,
                    TestPublisher>();
            });
        });

        // Ensure database is created before any request
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task PostBallast_ValidRequest_Returns201()
    {
        var request = new CreateBallastRecordRequest(-5, 10, "test@example.com");
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/ballast", content);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var id = await response.Content.ReadFromJsonAsync<int>();
        id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task PostBallast_InvalidEmail_Returns400()
    {
        var request = new CreateBallastRecordRequest(0, 0, "bad-email");
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/ballast", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetBallastById_ExistingRecord_Returns200()
    {
        // Seed a record
        var seedRequest = new CreateBallastRecordRequest(-1, 1, null);
        var seedContent = new StringContent(JsonSerializer.Serialize(seedRequest), Encoding.UTF8, "application/json");
        var seedResponse = await _client.PostAsync("/ballast", seedContent);
        var id = await seedResponse.Content.ReadFromJsonAsync<int>();

        var response = await _client.GetAsync($"/ballast/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<BallastRecordResponse>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(id);
    }

    [Fact]
    public async Task GetBallastById_NonExisting_Returns404()
    {
        var response = await _client.GetAsync("/ballast/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetBallastList_Returns200()
    {
        var response = await _client.GetAsync("/ballast");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var list = await response.Content.ReadFromJsonAsync<List<BallastRecordResponse>>();
        list.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteBallast_Existing_Returns204()
    {
        var seedRequest = new CreateBallastRecordRequest(-1, 1, null);
        var seedContent = new StringContent(JsonSerializer.Serialize(seedRequest), Encoding.UTF8, "application/json");
        var seedResponse = await _client.PostAsync("/ballast", seedContent);
        var id = await seedResponse.Content.ReadFromJsonAsync<int>();

        var response = await _client.DeleteAsync($"/ballast/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteBallast_NonExisting_Returns404()
    {
        var response = await _client.DeleteAsync("/ballast/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
        _client.Dispose();
        _factory.Dispose();
    }

    private class TestPublisher : BallastTest.Infrastructure.Persistence.IPublisher
    {
        public Task Publish(object domainEvent, CancellationToken ct) => Task.CompletedTask;
    }
}
