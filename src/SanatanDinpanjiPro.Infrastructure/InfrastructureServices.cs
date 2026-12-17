using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SanatanDinpanjiPro.Core.Abstractions;
using SanatanDinpanjiPro.Infrastructure.Data;
using SanatanDinpanjiPro.Infrastructure.Geo;

namespace SanatanDinpanjiPro.Infrastructure;

public static class InfrastructureServices
{
    /// <summary>Database, Settings ও অবস্থান-তালিকার Service নিবন্ধন।</summary>
    public static IServiceCollection AddSanatanInfrastructure(this IServiceCollection services, AppDataPaths paths)
    {
        services.AddSingleton(paths);
        services.AddDbContextFactory<AppDbContext>(o => o.UseSqlite(ConnectionString(paths.DatabaseFile)));
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        services.AddSingleton<ISettingsStore, SqliteSettingsStore>();
        services.AddSingleton<IGazetteer, GeoNamesGazetteer>();
        return services;
    }

    public static string ConnectionString(string databaseFile) => new SqliteConnectionStringBuilder
    {
        DataSource = databaseFile,
        Mode = SqliteOpenMode.ReadWriteCreate,
        ForeignKeys = true,
        Cache = SqliteCacheMode.Private,
    }.ToString();
}
