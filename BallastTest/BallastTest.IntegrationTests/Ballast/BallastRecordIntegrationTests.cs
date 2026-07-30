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

using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BallastTest.Contracts.Ballast;
using BallastTest.Domain.Ballast;
using BallastTest.Domain.Ballast.Events;
using BallastTest.Infrastructure.Persistence;
using BallastTest.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BallastTest.IntegrationTests.Ballast;

public class BallastRecordIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IDisposable
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public BallastRecordIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
        _client = factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    [Fact]
    public async Task CreateBallastRecord_FullLifecycle_ReturnsCorrectData()
    {
        var request = new CreateBallastRecordRequest(-10, 20, "integration@test.com");
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var postResponse = await _client.PostAsync("/ballast", content);
        postResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var id = await postResponse.Content.ReadFromJsonAsync<int>();
        id.Should().BeGreaterThan(0);

        var getResponse = await _client.GetAsync($"/ballast/{id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await getResponse.Content.ReadFromJsonAsync<BallastRecordResponse>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(id);
        dto.LesserValue.Should().Be(-10);
        dto.UpperValue.Should().Be(20);
        dto.EmailAddress.Should().Be("integration@test.com");
    }

    [Fact]
    public async Task CreateBallastRecord_DomainEventIsDispatched()
    {
        var request = new CreateBallastRecordRequest(-5, 5, null);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        await _client.PostAsync("/ballast", content);

        var events = _factory.EventCollector.GetEvents();
        events.Should().ContainSingle();
        events.Single().Should().BeOfType<BallastRecordCreated>();
    }

    [Fact]
    public async Task CreateBallastRecord_InvalidLesserValue_ReturnsBadRequest()
    {
        var request = new CreateBallastRecordRequest(5, 10, null);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/ballast", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateBallastRecord_InvalidUpperValue_ReturnsBadRequest()
    {
        var request = new CreateBallastRecordRequest(0, -5, null);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/ballast", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ListBallastRecords_AfterCreatingMultiple_ReturnsAll()
    {
        for (int i = 0; i < 3; i++)
        {
            var req = new CreateBallastRecordRequest(-i - 1, i + 1, $"user{i}@test.com");
            var c = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");
            var resp = await _client.PostAsync("/ballast", c);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        var listResponse = await _client.GetAsync("/ballast");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var list = await listResponse.Content.ReadFromJsonAsync<List<BallastRecordResponse>>();
        list.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetBallastRecord_NonExistent_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/ballast/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ValueRange_ComplexProperty_RoundTripsCorrectly()
    {
        var request = new CreateBallastRecordRequest(-100, 200, null);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var postResponse = await _client.PostAsync("/ballast", content);
        var id = await postResponse.Content.ReadFromJsonAsync<int>();

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var record = await context.BallastRecords.AsNoTracking().SingleAsync(r => r.Id == new BallastRecordId(id));

        record.Range.LesserValue.Should().Be(-100);
        record.Range.UpperValue.Should().Be(200);
    }

    [Fact]
    public async Task CreateBallastRecord_WithInvalidEmail_ReturnsBadRequest()
    {
        var request = new CreateBallastRecordRequest(0, 0, "not-an-email");
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/ballast", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteBallastRecord_RemovesRecord()
    {
        var request = new CreateBallastRecordRequest(-5, 5, "delete@test.com");
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

        var postResponse = await _client.PostAsync("/ballast", content);
        postResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var id = await postResponse.Content.ReadFromJsonAsync<int>();

        var deleteResponse = await _client.DeleteAsync($"/ballast/{id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/ballast/{id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
