using FinanceHub.Modules.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Modules.Core.Data;

public class CoreDbContext(DbContextOptions<CoreDbContext> options) : DbContext(options)
{
    public DbSet<JobConfiguration> JobConfigurations => Set<JobConfiguration>();
    public DbSet<DataSourceConfiguration> DataSourceConfigurations => Set<DataSourceConfiguration>();
    public DbSet<JobExecutionLog> JobExecutionLogs => Set<JobExecutionLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobConfiguration>().HasKey(x => x.Id);
        modelBuilder.Entity<DataSourceConfiguration>().HasKey(x => x.Id);
        modelBuilder.Entity<JobExecutionLog>().HasKey(x => x.Id);
    }
}
