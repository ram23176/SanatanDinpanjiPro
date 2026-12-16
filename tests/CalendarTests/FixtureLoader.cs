using System.Globalization;
using System.Text.Json;

namespace CalendarTests;

public sealed record FixtureCase(DateTime Utc, double Expected);

public sealed record Fixture(string Source, string Retrieved, IReadOnlyList<FixtureCase> Cases);

internal static class FixtureLoader
{
    public static string PathOf(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures", name);

    public static bool Exists(string name) => File.Exists(PathOf(name));

    public static Fixture LoadLongitude(string name)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(PathOf(name)));
        var root = doc.RootElement;
        var cases = root.GetProperty("cases").EnumerateArray()
            .Select(c => new FixtureCase(
                DateTime.Parse(c.GetProperty("utc").GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal),
                c.GetProperty("expected").GetDouble()))
            .ToList();
        return new Fixture(root.GetProperty("source").GetString()!, root.GetProperty("retrieved").GetString()!, cases);
    }
}
