namespace GenericReportGenerator.Migrations.Seeding;

/// <summary>
/// Container for config section of GeoNames seeding. Part of Options pattern.
/// </summary>
public record GeoNamesSeedingOptions
{
    public const string SectionName = "Seeding:GeoNames";

    /// <summary>
    /// Path to the manually downloaded GeoNames dump file.
    /// Relative paths are resolved against the content root.
    /// </summary>
    public required string FilePath { get; init; }
}
