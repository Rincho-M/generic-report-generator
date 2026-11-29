using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenericReportGenerator.Infrastructure.Features.Cities;

/// <summary>
/// Represents a city entity seeded from GeoNames dump.
/// </summary>
public class City
{
    /// <summary>
    /// GeoNames id.
    /// </summary>
    public long Id { get; set; }

    public required string Name { get; set; }

    public required string AsciiName { get; set; }

    /// <summary>
    /// Lowercased ascii name. Used for case-insensitive prefix search.
    /// </summary>
    public required string SearchName { get; set; }

    public required string CountryCode { get; set; }

    public string? Admin1Code { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public long Population { get; set; }

    public class EntityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("city", "geocoding");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.AsciiName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.SearchName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.CountryCode)
                .IsRequired()
                .HasMaxLength(2);

            builder.Property(x => x.Admin1Code)
                .IsRequired(false)
                .HasMaxLength(20);

            builder.Property(x => x.Latitude)
                .IsRequired();

            builder.Property(x => x.Longitude)
                .IsRequired();

            builder.Property(x => x.Population)
                .IsRequired();

            builder.HasIndex(x => x.SearchName)
                .HasOperators("text_pattern_ops");
        }
    }
}
