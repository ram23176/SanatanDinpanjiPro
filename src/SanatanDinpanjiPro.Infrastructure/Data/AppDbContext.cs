using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SanatanDinpanjiPro.Infrastructure.Data;

/// <summary>
/// অ্যাপের SQLite Database। Schema-র প্রতিটি পরিবর্তন নতুন EF Core Migration হিসেবে যুক্ত হয় (Migrations ফোল্ডার)।
/// Phase 4: AppSettings, Locations। বাকি টেবিল (Documentation/DATABASE_SCHEMA.md) পরের Phase-এ নতুন Migration-এ।
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppSettingEntity> AppSettings => Set<AppSettingEntity>();
    public DbSet<LocationEntity> Locations => Set<LocationEntity>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppSettingEntity>(e =>
        {
            e.ToTable("AppSettings");
            e.HasKey(x => x.Key);
            e.Property(x => x.Key).HasMaxLength(100);
            e.Property(x => x.Value).IsRequired().HasMaxLength(4000);
        });

        b.Entity<LocationEntity>(e =>
        {
            e.ToTable("Locations", t =>
            {
                t.HasCheckConstraint("CK_Locations_Latitude", "\"Latitude\" BETWEEN -90 AND 90");
                t.HasCheckConstraint("CK_Locations_Longitude", "\"Longitude\" BETWEEN -180 AND 180");
                t.HasCheckConstraint("CK_Locations_Elevation", "\"ElevationM\" BETWEEN -500 AND 9000");
                t.HasCheckConstraint("CK_Locations_TimeZone", "length(\"TimeZoneId\") > 0");
            });
            e.HasKey(x => x.Id);
            e.Property(x => x.CountryCode).HasMaxLength(2);
            foreach (var name in new[] { nameof(LocationEntity.CountryEn), nameof(LocationEntity.CountryBn), nameof(LocationEntity.StateEn),
                         nameof(LocationEntity.StateBn), nameof(LocationEntity.DistrictEn), nameof(LocationEntity.DistrictBn),
                         nameof(LocationEntity.NameEn), nameof(LocationEntity.NameBn) })
                e.Property(name).HasMaxLength(200);
            e.Property(x => x.TimeZoneId).IsRequired().HasMaxLength(64);
            e.HasIndex(x => new { x.CountryCode, x.StateEn, x.NameEn });
            e.HasIndex(x => x.GeoNameId);
        });
    }
}

/// <summary>`dotnet ef migrations add` চালানোর জন্য (রানটাইমে ব্যবহৃত হয় না)।</summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite("Data Source=design-time.db").Options);
}
