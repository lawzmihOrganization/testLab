using AlertLab.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AlertDb>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AlertDb>().Database.EnsureCreated();

app.MapGet("/health", () => "OK");

app.MapGet("/alerts", async (AlertDb db) =>
    await db.Alerts.OrderByDescending(a => a.Id).Take(50).ToListAsync());

app.MapPost("/alerts", async (AlertRequest request, AlertDb db) =>
{
    if (AlertValidator.Validate(request) is { } error)
        return Results.BadRequest(error);

    var alert = new Alert { Level = request.Level!, Message = request.Message!, CreatedAt = DateTime.UtcNow };
    db.Alerts.Add(alert);
    await db.SaveChangesAsync();
    return Results.Created($"/alerts/{alert.Id}", alert);
});

app.Run();
