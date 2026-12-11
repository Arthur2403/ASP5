using Microsoft.EntityFrameworkCore;
using NotificationsApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=notifications.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddSingleton<NotificationBroadcaster>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

NotificationEndpoints.MapLevel1(app);
NotificationEndpoints.MapLevel2(app);
SseEndpoints.MapLevel3(app);

app.MapPost("/api/notifications", async (
    Notification notification,
    AppDbContext db,
    NotificationBroadcaster broadcaster,
    CancellationToken ct) =>
{
    notification.CreatedAt = DateTime.UtcNow;
    db.Notifications.Add(notification);
    await db.SaveChangesAsync(ct);
    await broadcaster.BroadcastAsync(notification.Message, ct);

    return Results.Created($"/api/notifications/{notification.Id}", notification);
});

app.Run();