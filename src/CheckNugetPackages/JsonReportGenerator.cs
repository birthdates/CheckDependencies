using System.Text.Json;

namespace CheckNugetPackages;

public static class JsonReportGenerator
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void Generate(string filePath, string reportTitle, List<PackageEntry> packages, List<string> ignoredPackages, ParsedArguments arguments)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var included = packages
            .Where(p => !ignoredPackages.Any(p.Name.StartsWith))
            .ToList();

        var summary = new
        {
            totalPackages = included.Count,
            vulnerableCount = included.Count(p => !string.IsNullOrWhiteSpace(p.ResolvedVersion?.Vulnerabilities)),
            deprecatedCount = included.Count(p => !string.IsNullOrWhiteSpace(p.ResolvedVersion?.Deprecated)),
            outdatedCount = included.Count(p =>
                arguments.CheckLatest &&
                p.LatestVersion?.Version != null &&
                !string.Equals(p.ResolvedVersion?.Version, p.LatestVersion.Version, StringComparison.OrdinalIgnoreCase)),
            uniqueLicenses = included
                .Select(p => p.ResolvedVersion?.License)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count()
        };

        var payload = new
        {
            title = reportTitle,
            generatedAt = DateTimeOffset.Now.ToString("O"),
            options = new
            {
                arguments.IncludeTransitive,
                arguments.CheckLatestPatch,
                arguments.CheckLatestMinor,
                arguments.CheckLatest,
                arguments.IncludePrerelease
            },
            summary,
            packages = included.Select(p => new
            {
                name = p.Name,
                requestedVersion = p.Version,
                projects = p.Projects,
                resolved = p.ResolvedVersion,
                latestPatch = arguments.CheckLatestPatch ? p.LatestPatchVersion : null,
                latestMinor = arguments.CheckLatestMinor ? p.LatestMinorVersion : null,
                latest = arguments.CheckLatest ? p.LatestVersion : null
            })
        };

        File.WriteAllText(filePath, JsonSerializer.Serialize(payload, SerializerOptions));
    }
}
