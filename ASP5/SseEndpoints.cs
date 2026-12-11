namespace NotificationsApi;

public static class SseEndpoints
{
    public static void MapLevel3(WebApplication app)
    {
        app.MapGet("/api/notifications/stream", async (
            HttpContext ctx,
            NotificationBroadcaster broadcaster,
            CancellationToken ct) =>
        {
            ctx.Response.Headers.ContentType = "text/event-stream";
            ctx.Response.Headers.CacheControl = "no-cache";

            try
            {
                await foreach (var msg in broadcaster.SubscribeAsync(ct))
                {
                    await ctx.Response.WriteAsync($"data: {msg}\n\n", ct);
                    await ctx.Response.Body.FlushAsync(ct);
                }
            }
            catch (OperationCanceledException)
            {
            }
        });
    }
}