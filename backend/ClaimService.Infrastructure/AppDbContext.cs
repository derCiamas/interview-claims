using Microsoft.EntityFrameworkCore;

namespace ClaimService.Infrastructure;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Payout> Payouts => Set<Payout>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();
}
