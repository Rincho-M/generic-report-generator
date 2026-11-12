using GenericReportGenerator.Infrastructure.Common.Outbox;
using GenericReportGenerator.Infrastructure.Features.Cities;
using GenericReportGenerator.Infrastructure.Features.WeatherReports;
using Microsoft.EntityFrameworkCore;

namespace GenericReportGenerator.Infrastructure.Common;

public class AppDbContext : DbContext
{
    public DbSet<Report> WeatherReports { get; set; }

    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    public DbSet<City> Cities { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
