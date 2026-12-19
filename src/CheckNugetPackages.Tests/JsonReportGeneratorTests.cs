using System.Text.Json;

namespace CheckNugetPackages.Tests;

public class JsonReportGeneratorTests : IDisposable
{
    private readonly string _tempDir;

    public JsonReportGeneratorTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"CheckDepsJsonTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    [Fact]
    public void Generate_WritesValidJsonWithSummaryAndPackages()
    {
        var outputPath = Path.Combine(_tempDir, "packages.json");
        var packages = new List<PackageEntry>
        {
            new(
                "Newtonsoft.Json",
                "13.0.1",
                "DemoApi",
                new VersionEntry("13.0.1", "MIT", "https://www.nuget.org/packages/Newtonsoft.Json/13.0.1", "2021-03-22", null, null),
                new VersionEntry("13.0.3", "MIT", "https://www.nuget.org/packages/Newtonsoft.Json/13.0.3", "2023-03-08", null, null)),
            new(
                "Legacy.Pkg",
                "1.0.0",
                "DemoApi",
                new VersionEntry("1.0.0", "Apache-2.0", "https://www.nuget.org/packages/Legacy.Pkg/1.0.0", "2019-01-10", "Use Modern.Pkg instead", "CVE-2024-0001 (High)"),
                new VersionEntry("1.0.0", "Apache-2.0", "https://www.nuget.org/packages/Legacy.Pkg/1.0.0", "2019-01-10", "Use Modern.Pkg instead", "CVE-2024-0001 (High)"))
        };

        var args = new ParsedArguments([_tempDir], ["json"], _tempDir, CheckLatest: true);
        JsonReportGenerator.Generate(outputPath, "NuGet Audit", packages, [], args);

        Assert.True(File.Exists(outputPath));
        using var doc = JsonDocument.Parse(File.ReadAllText(outputPath));
        var root = doc.RootElement;
        Assert.Equal("NuGet Audit", root.GetProperty("title").GetString());
        var summary = root.GetProperty("summary");
        Assert.Equal(2, summary.GetProperty("totalPackages").GetInt32());
        Assert.Equal(1, summary.GetProperty("vulnerableCount").GetInt32());
        Assert.Equal(1, summary.GetProperty("deprecatedCount").GetInt32());
        Assert.Equal(1, summary.GetProperty("outdatedCount").GetInt32());
        Assert.Equal(2, summary.GetProperty("uniqueLicenses").GetInt32());
        Assert.Equal(2, root.GetProperty("packages").GetArrayLength());
    }

    [Fact]
    public void ParseParameters_HandlesJsonReportTypeAndSingleQuoteEdgeCase()
    {
        var parsed = CommandLineParser.ParseParameters(["\"", "--report-type", "json", "html"]);
        Assert.Contains("json", parsed.ReportTypes);
        Assert.Contains("html", parsed.ReportTypes);
    }
}
