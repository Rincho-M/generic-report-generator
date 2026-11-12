using GenericReportGenerator.Infrastructure.Common;
using GenericReportGenerator.Migrations.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Configuration.
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    string? connectionString = builder.Configuration.GetConnectionString("Database");
    options.UseNpgsql(connectionString, dbBuilder =>
    {
        // This line and -TargetProject parameter in Add-Migration command, force ef to store migrations in this project.
        dbBuilder.MigrationsAssembly(typeof(Program).Assembly);
    });
});
builder.Services.AddScoped<GeoNamesSeeder>();

IHost host = builder.Build();

// Migrations.
using IServiceScope scope = host.Services.CreateScope();
AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
ILogger logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

try
{
    logger.LogInformation("Applying database migrations...");
    logger.LogInformation("If target database is clean, a harmless error about missing table can occur.");

    IEnumerable<string> pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
    int migrationsCount = pendingMigrations.Count();

    if (migrationsCount > 0)
    {
        logger.LogInformation($"Found {migrationsCount} pending migrations.");

        await dbContext.Database.MigrateAsync();

        logger.LogInformation("Migrations applied successfully.");
    }
    else
    {
        logger.LogInformation("No pending migrations found. Database is up to date.");
    }
}
catch (Exception exception)
{
    logger.LogCritical(exception, "Database migration failed.");
    throw;
}

// Seeding.
try
{
    GeoNamesSeedingOptions seedingOptions = builder.Configuration
        .GetRequiredSection(GeoNamesSeedingOptions.SectionName)
        .Get<GeoNamesSeedingOptions>()!;
    string seedingFilePath = Path.GetFullPath(seedingOptions.FilePath, builder.Environment.ContentRootPath);

    GeoNamesSeeder seeder = scope.ServiceProvider.GetRequiredService<GeoNamesSeeder>();
    await seeder.SeedAsync(seedingFilePath, CancellationToken.None);
}
catch (Exception exception)
{
    logger.LogCritical(exception, "Database seeding failed.");
    throw;
}

// To resolve ambiguity issues with 'Program' class in test projects.
namespace GenericReportGenerator.Migrations
{
    public static partial class Program { }
}