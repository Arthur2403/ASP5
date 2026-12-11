using Microsoft.EntityFrameworkCore;

namespace NotificationsApi;

public static class NotificationEndpoints
{
    public static void MapLevel1(WebApplication app)
    {
        app.MapGet("/api/notifications/{userId}/unread", async (AppDbContext db, int userId, CancellationToken ct) =>
        {
            var unread = await db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(ct);

            return Results.Ok(unread);
        });

        app.MapPost("/api/notifications/{userId}/mark-read", async (AppDbContext db, int userId, CancellationToken ct) =>
        {
            var updatedCount = await db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.IsRead, true), ct);

            return Results.Ok(new { updatedCount });
        });
    }

    public static void MapLevel2(WebApplication app)
    {
        app.MapGet("/api/notifications/{userId}/long-poll", async (AppDbContext db, int userId, CancellationToken ct) =>
        {
            while (!ct.IsCancellationRequested)
            {
                var unread = await db.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .OrderByDescending(n => n.CreatedAt)
                    .ToListAsync(ct);

                if (unread.Count > 0)
                {
                    return Results.Ok(unread);
                }

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), ct);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            return Results.NoContent();
        });
    }
}