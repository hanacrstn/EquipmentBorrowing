using System.Text.Json.Serialization;
using EquipmentBorrowing.Api.Contracts;
using EquipmentBorrowing.Api;
using EquipmentBorrowing.Application.Services;
using EquipmentBorrowing.Infrastructure.Persistence;
using EquipmentBorrowing.Infrastructure.Repositories;
using Microsoft.AspNetCore.Routing;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextFactory<EquipmentBorrowingDbContext>(
    EquipmentBorrowingDbContextFactory.Configure);
builder.Services.AddSingleton<ILab4Repository, Lab4Repository>();
if (builder.Environment.IsEnvironment("Lab6Verification"))
    builder.Services.AddSingleton<TimeProvider>(new VerificationClock());
builder.Services.AddSingleton<Lab4Service>();
builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow);
var app = builder.Build();

app.Use(async (context, next) =>
{
    ApiError? error = null;
    int status = 0;
    try
    {
        await next(context);
        if (!context.Response.HasStarted && context.Response.StatusCode is 404 or 405)
        {
            status = context.Response.StatusCode;
            error = status == 404 ? new("not_found", "Route not found.")
                : new("method_not_allowed", "HTTP method is not allowed for this route.");
        }
    }
    catch (BadHttpRequestException) when (!context.Response.HasStarted)
    {
        status = 400;
        error = new("invalid_request", "The request body or parameter is invalid.");
    }
    catch (Lab4Problem ex) when (!context.Response.HasStarted)
    {
        (status, var code) = ex.Unknown ? (500, "commit_outcome_unknown") : ex.Kind switch
        {
            Lab4Error.Missing => (404, "not_found"),
            Lab4Error.Conflict => (409, "conflict"),
            Lab4Error.Persistence => (500, "database_error"),
            _ => (400, "invalid_request")
        };
        if (status == 500)
            app.Logger.LogWarning("Request {TraceId} encountered {Code}", context.TraceIdentifier, code);
        error = new(code, ex.Message);
    }
    catch (Exception ex) when (!context.Response.HasStarted)
    {
        app.Logger.LogError("Request {TraceId} failed with {ErrorType}", context.TraceIdentifier, ex.GetType().Name);
        status = 500;
        error = new("server_error", "The server could not complete the request.");
    }

    if (error is not null)
    {
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(error);
    }
});

app.MapGet("/openapi/v1.json", () =>
    Results.File(Path.Combine(AppContext.BaseDirectory, "openapi-v1.json"), "application/json"));
ApiEndpoints.Map(app.MapGroup("/api/v1"));
app.Run();

// Activated only by the isolated regression host.
internal sealed class VerificationClock : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(2026, 11, 10, 12, 0, 0, TimeSpan.Zero);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
