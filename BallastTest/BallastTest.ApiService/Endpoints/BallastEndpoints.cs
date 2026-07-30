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

using BallastTest.Application.Ballast.Commands;
using BallastTest.Application.Ballast.Queries;
using BallastTest.Contracts.Ballast;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BallastTest.ApiService.Endpoints;

public static class BallastEndpoints
{
    public static IEndpointRouteBuilder MapBallastEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/ballast");

        group.MapPost("", async (CreateBallastRecordRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new CreateBallastRecordCommand(
                request.LesserValue,
                request.UpperValue,
                request.EmailAddress);

            var result = await sender.Send(command, ct);

            return result.IsSuccess
                ? Results.Created($"/ballast/{result.Value}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        });

        group.MapGet("{id:int}", async ([FromRoute] int id, ISender sender, CancellationToken ct) =>
        {
            var query = new GetBallastRecordByIdQuery(id);
            var result = await sender.Send(query, ct);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        });

        group.MapPut("{id:int}", async ([FromRoute] int id, CreateBallastRecordRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new UpdateBallastRecordCommand(
                id,
                request.LesserValue,
                request.UpperValue,
                request.EmailAddress);

            var result = await sender.Send(command, ct);

            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.Error });
        });

        group.MapGet("", async (ISender sender, CancellationToken ct) =>
        {
            var query = new ListBallastRecordsQuery();
            var result = await sender.Send(query, ct);
            return Results.Ok(result);
        });

        group.MapDelete("{id:int}", async ([FromRoute] int id, ISender sender, CancellationToken ct) =>
        {
            var command = new DeleteBallastRecordCommand(id);
            var result = await sender.Send(command, ct);

            return result.IsSuccess
                ? Results.NoContent()
                : Results.NotFound(new { error = result.Error });
        });

        return app;
    }
}
