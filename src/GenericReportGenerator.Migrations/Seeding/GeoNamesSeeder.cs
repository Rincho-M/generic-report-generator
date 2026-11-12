using System.Globalization;
using GenericReportGenerator.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;

namespace GenericReportGenerator.Migrations.Seeding;

/// <summary>
/// Seeds the city table from a manually downloaded GeoNames dump file.
/// </summary>
public class GeoNamesSeeder
{
    private const string CopyCommand =
        """
        COPY geocoding.city ("Id", "Name", "AsciiName", "SearchName", "CountryCode", "Admin1Code", "Latitude", "Longitude", "Population")
        FROM STDIN (FORMAT BINARY)
        """;

    // Column indexes of GeoNames dump format. See https://download.geonames.org/export/dump/readme.txt.
    private const int IdColumn = 0;
    private const int NameColumn = 1;
    private const int AsciiNameColumn = 2;
    private const int LatitudeColumn = 4;
    private const int LongitudeColumn = 5;
    private const int CountryCodeColumn = 8;
    private const int Admin1CodeColumn = 10;
    private const int PopulationColumn = 14;

    private readonly AppDbContext _dbContext;

    private readonly ILogger<GeoNamesSeeder> _logger;

    public GeoNamesSeeder(AppDbContext dbContext, ILogger<GeoNamesSeeder> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedAsync(string filePath, CancellationToken ct)
    {
        if (await _dbContext.Cities.AnyAsync(ct))
        {
            _logger.LogInformation("City table is not empty. Skipping seeding.");
            return;
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"GeoNames dump not found at '{filePath}'. " +
                "Download https://download.geonames.org/export/dump/cities500.zip and unzip it to that path.",
                filePath);
        }

        _logger.LogInformation("Seeding city table from {FilePath}...", filePath);

        await _dbContext.Database.OpenConnectionAsync(ct);
        NpgsqlConnection connection = (NpgsqlConnection)_dbContext.Database.GetDbConnection();

        long rowsCount = 0;
        await using (NpgsqlBinaryImporter importer = await connection.BeginBinaryImportAsync(CopyCommand, ct))
        {
            foreach (string line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                await WriteRow(importer, line.Split('\t'), ct);
                rowsCount++;
            }

            await importer.CompleteAsync(ct);
        }

        _logger.LogInformation("Seeded {RowsCount} cities.", rowsCount);
    }

    private static async Task WriteRow(NpgsqlBinaryImporter importer, string[] columns, CancellationToken ct)
    {
        string name = columns[NameColumn];
        string asciiName = string.IsNullOrEmpty(columns[AsciiNameColumn]) ? name : columns[AsciiNameColumn];
        string admin1Code = columns[Admin1CodeColumn];

        await importer.StartRowAsync(ct);
        await importer.WriteAsync(long.Parse(columns[IdColumn], CultureInfo.InvariantCulture), NpgsqlDbType.Bigint, ct);
        await importer.WriteAsync(name, NpgsqlDbType.Varchar, ct);
        await importer.WriteAsync(asciiName, NpgsqlDbType.Varchar, ct);
        await importer.WriteAsync(asciiName.ToLowerInvariant(), NpgsqlDbType.Varchar, ct);
        await importer.WriteAsync(columns[CountryCodeColumn], NpgsqlDbType.Varchar, ct);
        if (string.IsNullOrEmpty(admin1Code))
        {
            await importer.WriteNullAsync(ct);
        }
        else
        {
            await importer.WriteAsync(admin1Code, NpgsqlDbType.Varchar, ct);
        }
        await importer.WriteAsync(double.Parse(columns[LatitudeColumn], CultureInfo.InvariantCulture), NpgsqlDbType.Double, ct);
        await importer.WriteAsync(double.Parse(columns[LongitudeColumn], CultureInfo.InvariantCulture), NpgsqlDbType.Double, ct);
        await importer.WriteAsync(long.Parse(columns[PopulationColumn], CultureInfo.InvariantCulture), NpgsqlDbType.Bigint, ct);
    }
}
