using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BICalendarEventsDb>(opt => opt.UseInMemoryDatabase("BICalendarEvents"));
//builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "BICalendarEventsAPI";
    config.Title = "BICalendarEvents v1";
    config.Version = "v1";
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(config =>
    {
        config.DocumentTitle = "BICalendarEventsAPI";
        config.Path = "/swagger";
        config.DocumentPath = "/swagger/{documentName}/swagger.json";
        config.DocExpansion = "list";
    });
}
app.MapGet("/BICalendarEvents", async (
    [AsParameters] BICalendarEventsOptions param,
    CancellationToken ct) =>
{
    try
    {
        var json = await FetchBICalendarEvents.FetchAsync(param, ct);
        return Results.Content(json, "application/json");
    }
    catch (HttpRequestException httpEx)
    {
        return Results.Problem(
            title: "Upstream API error",
            detail: httpEx.Message,
            statusCode: StatusCodes.Status502BadGateway);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Unhandled error",
            detail: ex.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
})
.WithName("GetBICalendarEvents")
.Produces(StatusCodes.Status200OK, contentType: "application/json")
.ProducesProblem(StatusCodes.Status502BadGateway)
.ProducesProblem(StatusCodes.Status500InternalServerError);

app.Run();


public class BICalendarEventsDb : DbContext
{
    public BICalendarEventsDb(DbContextOptions<BICalendarEventsDb> options) : base(options) { }
}
