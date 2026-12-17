using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SanatanDinpanjiPro.Core.Abstractions;

namespace SanatanDinpanjiPro.Infrastructure.Data;

/// <summary>
/// ফোল্ডার তৈরি → অখণ্ডতা যাচাই (PRAGMA quick_check) → Migration প্রয়োগ → AppSettings['SchemaVersion']।
/// ক্ষতিগ্রস্ত Database পেলে Exception দেয় — নীরবে মুছে নতুন তৈরি করে না, যাতে ব্যবহারকারীর ডেটা হারায় না।
/// </summary>
public sealed class DatabaseInitializer(IDbContextFactory<AppDbContext> factory, AppDataPaths paths) : IDatabaseInitializer
{
    public const string SchemaVersionKey = "SchemaVersion";
    private const int SqliteCorrupt = 11, SqliteNotADb = 26;

    public async Task<DatabaseInitResult> InitializeAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(paths.DataDir);
        var created = !File.Exists(paths.DatabaseFile) || new FileInfo(paths.DatabaseFile).Length == 0;

        await using var db = await factory.CreateDbContextAsync(cancellationToken);

        int pending;
        try
        {
            if (!created)
            {
                var check = await db.Database.SqlQueryRaw<string>("PRAGMA quick_check").ToListAsync(cancellationToken);
                if (check.Count != 1 || !string.Equals(check[0], "ok", StringComparison.OrdinalIgnoreCase))
                    throw new DatabaseCorruptException(paths.DatabaseFile, string.Join("; ", check.Take(5)));
            }

            pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).Count();
            await db.Database.MigrateAsync(cancellationToken);
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex) when (ex.SqliteErrorCode is SqliteCorrupt or SqliteNotADb)
        {
            throw new DatabaseCorruptException(paths.DatabaseFile, ex.Message);
        }
        var version = (await db.Database.GetAppliedMigrationsAsync(cancellationToken)).Count();

        var row = await db.AppSettings.FindAsync([SchemaVersionKey], cancellationToken);
        var value = version.ToString(CultureInfo.InvariantCulture);
        if (row is null)
            db.AppSettings.Add(new AppSettingEntity { Key = SchemaVersionKey, Value = value, UpdatedAt = DateTime.UtcNow });
        else if (row.Value != value)
        {
            row.Value = value;
            row.UpdatedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(cancellationToken);

        return new DatabaseInitResult(paths.DatabaseFile, version, pending, created);
    }

    /// <summary>
    /// ক্ষতিগ্রস্ত Database মুছে না ফেলে আলাদা নামে সরিয়ে রাখে (sanatan.db.corrupt-yyyyMMdd-HHmmss),
    /// যাতে পরে উদ্ধার বা পরীক্ষা করা যায়। শুধু ব্যবহারকারীর সম্মতিতে ডাকা হয়। নতুন পথ ফেরত দেয়।
    /// </summary>
    public static string QuarantineDatabase(AppDataPaths paths)
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var target = $"{paths.DatabaseFile}.corrupt-{stamp}";
        File.Move(paths.DatabaseFile, target);
        foreach (var suffix in new[] { "-wal", "-shm", "-journal" })
            if (File.Exists(paths.DatabaseFile + suffix)) File.Move(paths.DatabaseFile + suffix, target + suffix);
        return target;
    }
}

public sealed class DatabaseCorruptException(string path, string detail)
    : Exception($"Database integrity check failed for '{path}': {detail}")
{
    public string DatabasePath { get; } = path;
}
