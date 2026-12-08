
using Microsoft.EntityFrameworkCore;

namespace HiveFlow.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext   
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Entity configurations will be registered here.
    }
}
