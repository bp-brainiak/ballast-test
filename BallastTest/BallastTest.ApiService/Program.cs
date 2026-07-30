using BallastTest.ApiService.Endpoints;
using BallastTest.Application;
using BallastTest.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("BALLLAST-DATABASE");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddInfrastructure(connectionString);
}

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapBallastEndpoints();
app.MapDefaultEndpoints();

app.Run();

public partial class Program { }
