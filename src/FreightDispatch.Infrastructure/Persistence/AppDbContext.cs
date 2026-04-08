using FreightDispatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreightDispatch.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Load> Loads => Set<Load>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Broker> Brokers => Set<Broker>();
    public DbSet<SystemConfig> SystemConfigs => Set<SystemConfig>();
    public DbSet<CsvStatusMapping> CsvStatusMappings => Set<CsvStatusMapping>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemConfig>().HasKey(x => x.Key);
        modelBuilder.Entity<Load>().HasIndex(x => x.LoadNumber).IsUnique();
    }
}
