using Microsoft.EntityFrameworkCore;

namespace NotificationsApi;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Notification> Notifications => Set<Notification>();
}