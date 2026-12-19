using System.Net;

namespace CheckNugetPackages;

public static class HtmlReportGenerator
{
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

        var totalPackages = included.Count;
        var vulnerableCount = included.Count(p => !string.IsNullOrWhiteSpace(p.ResolvedVersion?.Vulnerabilities));
        var deprecatedCount = included.Count(p => !string.IsNullOrWhiteSpace(p.ResolvedVersion?.Deprecated));
        var outdatedCount = included.Count(p =>
            (arguments.CheckLatest && p.LatestVersion?.Version != null && !string.Equals(p.ResolvedVersion?.Version, p.LatestVersion.Version, StringComparison.OrdinalIgnoreCase)) ||
            (arguments.CheckLatestMinor && p.LatestMinorVersion?.Version != null && !string.Equals(p.ResolvedVersion?.Version, p.LatestMinorVersion.Version, StringComparison.OrdinalIgnoreCase)) ||
            (arguments.CheckLatestPatch && p.LatestPatchVersion?.Version != null && !string.Equals(p.ResolvedVersion?.Version, p.LatestPatchVersion.Version, StringComparison.OrdinalIgnoreCase)));
        var uniqueLicenses = included
            .Select(p => p.ResolvedVersion?.License)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        var generatedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz");
        var encodedTitle = WebUtility.HtmlEncode(reportTitle);

        using var fileStream = File.Open(filePath, FileMode.Create);
        using var sw = new StreamWriter(fileStream);

        sw.WriteLine("<!DOCTYPE html>");
        sw.WriteLine("<html lang=\"en\">");
        sw.WriteLine("<head>");
        sw.WriteLine("    <meta charset=\"utf-8\">");
        sw.WriteLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        sw.WriteLine($"    <title>{encodedTitle}</title>");
        sw.WriteLine("    <style>");
        sw.WriteLine("        :root {");
        sw.WriteLine("            --bg: #0d1117; --surface: #161b22; --surface-hover: #1f2937;");
        sw.WriteLine("            --border: #30363d; --text: #e6edf3; --muted: #8b949e;");
        sw.WriteLine("            --accent: #58a6ff; --ok: #3fb950; --warn: #d29922; --danger: #f85149;");
        sw.WriteLine("            --ok-bg: rgba(63,185,80,0.14); --warn-bg: rgba(210,153,34,0.14); --danger-bg: rgba(248,81,73,0.14);");
        sw.WriteLine("        }");
        sw.WriteLine("        * { box-sizing: border-box; }");
        sw.WriteLine("        body { margin: 0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background: var(--bg); color: var(--text); line-height: 1.5; }");
        sw.WriteLine("        .container { max-width: 1440px; margin: 0 auto; padding: 28px 24px 48px; }");
        sw.WriteLine("        header { display: flex; flex-wrap: wrap; justify-content: space-between; align-items: flex-end; gap: 16px; margin-bottom: 24px; border-bottom: 1px solid var(--border); padding-bottom: 18px; }");
        sw.WriteLine("        h1 { margin: 0; font-size: 1.75rem; font-weight: 700; letter-spacing: -0.02em; }");
        sw.WriteLine("        .subtitle { margin: 4px 0 0; color: var(--muted); font-size: 0.9rem; }");
        sw.WriteLine("        .kpi-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 14px; margin-bottom: 22px; }");
        sw.WriteLine("        .kpi-card { background: var(--surface); border: 1px solid var(--border); border-radius: 10px; padding: 16px 18px; }");
        sw.WriteLine("        .kpi-label { font-size: 0.78rem; text-transform: uppercase; letter-spacing: 0.05em; color: var(--muted); }");
        sw.WriteLine("        .kpi-value { font-size: 1.8rem; font-weight: 700; margin-top: 4px; font-variant-numeric: tabular-nums; }");
        sw.WriteLine("        .kpi-danger .kpi-value { color: var(--danger); }");
        sw.WriteLine("        .kpi-warn .kpi-value { color: var(--warn); }");
        sw.WriteLine("        .kpi-ok .kpi-value { color: var(--ok); }");
        sw.WriteLine("        .kpi-accent .kpi-value { color: var(--accent); }");
        sw.WriteLine("        .toolbar { display: flex; flex-wrap: wrap; gap: 10px; align-items: center; margin-bottom: 16px; }");
        sw.WriteLine("        .search-input { flex: 1 1 260px; max-width: 420px; background: var(--surface); border: 1px solid var(--border); border-radius: 8px; padding: 9px 14px; color: var(--text); font-size: 0.92rem; }");
        sw.WriteLine("        .search-input:focus { outline: none; border-color: var(--accent); }");
        sw.WriteLine("        .filter-btn { background: var(--surface); border: 1px solid var(--border); color: var(--text); border-radius: 999px; padding: 7px 14px; font-size: 0.85rem; cursor: pointer; transition: all 0.15s; }");
        sw.WriteLine("        .filter-btn:hover { background: var(--surface-hover); }");
        sw.WriteLine("        .filter-btn.active { background: var(--accent); border-color: var(--accent); color: #0d1117; font-weight: 600; }");
        sw.WriteLine("        .table-wrap { background: var(--surface); border: 1px solid var(--border); border-radius: 10px; overflow-x: auto; }");
        sw.WriteLine("        table { border-collapse: collapse; width: 100%; font-size: 0.88rem; }");
        sw.WriteLine("        th, td { border-bottom: 1px solid var(--border); padding: 10px 12px; text-align: left; vertical-align: middle; }");
        sw.WriteLine("        th { background: #1c2128; color: var(--muted); font-weight: 600; font-size: 0.78rem; text-transform: uppercase; letter-spacing: 0.04em; white-space: nowrap; }");
        sw.WriteLine("        thead tr:first-child th[colspan] { text-align: center; background: #22272e; color: var(--text); border-left: 1px solid var(--border); }");
        sw.WriteLine("        tbody tr:hover { background: var(--surface-hover); }");
        sw.WriteLine("        tbody tr:last-child td { border-bottom: none; }");
        sw.WriteLine("        a { color: var(--accent); text-decoration: none; }");
        sw.WriteLine("        a:hover { text-decoration: underline; }");
        sw.WriteLine("        .package-name { font-weight: 600; color: var(--text); white-space: nowrap; }");
        sw.WriteLine("        .version, .published-date { font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace; font-size: 0.84rem; white-space: nowrap; }");
        sw.WriteLine("        .license { font-size: 0.84rem; }");
        sw.WriteLine("        .projects { font-size: 0.83rem; color: var(--muted); max-width: 260px; }");
        sw.WriteLine("        .badge { display: inline-flex; align-items: center; gap: 4px; padding: 2px 8px; border-radius: 999px; font-size: 0.75rem; font-weight: 600; white-space: nowrap; }");
        sw.WriteLine("        .badge-ok { background: var(--ok-bg); color: var(--ok); }");
        sw.WriteLine("        .badge-warn { background: var(--warn-bg); color: var(--warn); }");
        sw.WriteLine("        .badge-danger { background: var(--danger-bg); color: var(--danger); }");
        sw.WriteLine("        .version-deprecated, .version-deprecated a { color: var(--warn); }");
        sw.WriteLine("        .version-vulnerable, .version-vulnerable a { color: var(--danger); font-weight: 600; }");
        sw.WriteLine("        .icon-deprecated, .icon-vulnerable { cursor: help; }");
        sw.WriteLine("        .empty-state { padding: 32px; text-align: center; color: var(--muted); display: none; }");
        sw.WriteLine("        footer { margin-top: 18px; color: var(--muted); font-size: 0.8rem; display: flex; justify-content: space-between; }");
        sw.WriteLine("    </style>");
        sw.WriteLine("</head>");
        sw.WriteLine("<body>");
        sw.WriteLine("<div class=\"container\">");
        sw.WriteLine("    <header>");
        sw.WriteLine("        <div>");
        sw.WriteLine($"            <h1>{encodedTitle}</h1>");
        sw.WriteLine($"            <p class=\"subtitle\">Generated on {WebUtility.HtmlEncode(generatedTimestamp)} &middot; CheckDependencies</p>");
        sw.WriteLine("        </div>");
        sw.WriteLine("    </header>");
        sw.WriteLine("    <section class=\"kpi-grid\">");
        sw.WriteLine($"        <div class=\"kpi-card kpi-accent\"><div class=\"kpi-label\">Total Packages</div><div class=\"kpi-value\">{totalPackages}</div></div>");
        sw.WriteLine($"        <div class=\"kpi-card kpi-danger\"><div class=\"kpi-label\">Vulnerable</div><div class=\"kpi-value\">{vulnerableCount}</div></div>");
        sw.WriteLine($"        <div class=\"kpi-card kpi-warn\"><div class=\"kpi-label\">Deprecated</div><div class=\"kpi-value\">{deprecatedCount}</div></div>");
        sw.WriteLine($"        <div class=\"kpi-card kpi-ok\"><div class=\"kpi-label\">Updates Available</div><div class=\"kpi-value\">{outdatedCount}</div></div>");
        sw.WriteLine($"        <div class=\"kpi-card\"><div class=\"kpi-label\">Unique Licenses</div><div class=\"kpi-value\">{uniqueLicenses}</div></div>");
        sw.WriteLine("    </section>");
        sw.WriteLine("    <div class=\"toolbar\">");
        sw.WriteLine("        <input type=\"search\" id=\"searchInput\" class=\"search-input\" placeholder=\"Search packages, licenses, or projects...\" />");
        sw.WriteLine("        <button class=\"filter-btn active\" data-filter=\"all\">All</button>");
        sw.WriteLine("        <button class=\"filter-btn\" data-filter=\"vulnerable\">Vulnerable</button>");
        sw.WriteLine("        <button class=\"filter-btn\" data-filter=\"deprecated\">Deprecated</button>");
        sw.WriteLine("        <button class=\"filter-btn\" data-filter=\"outdated\">Updates</button>");
        sw.WriteLine("    </div>");
        sw.WriteLine("    <div class=\"table-wrap\">");
        sw.WriteLine("    <table id=\"packagesTable\">");
        sw.WriteLine("        <thead>");
        sw.WriteLine("            <tr>");
        sw.WriteLine("                <th rowspan=\"2\">Name</th>");
        sw.WriteLine("                <th rowspan=\"2\">Version</th>");
        sw.WriteLine("                <th rowspan=\"2\">Status</th>");
        sw.WriteLine("                <th colspan=\"5\">Current Resolved Version</th>");
        if (arguments.CheckLatestPatch)
            sw.WriteLine("                <th colspan=\"5\">Latest Patch Version</th>");
        if (arguments.CheckLatestMinor)
            sw.WriteLine("                <th colspan=\"5\">Latest Minor Version</th>");
        if (arguments.CheckLatest)
            sw.WriteLine("                <th colspan=\"5\">Latest Version</th>");
        sw.WriteLine("                <th rowspan=\"2\">Projects</th>");
        sw.WriteLine("            </tr>");
        sw.WriteLine("            <tr>");
        WriteVersionHeaders(sw);
        if (arguments.CheckLatestPatch) WriteVersionHeaders(sw);
        if (arguments.CheckLatestMinor) WriteVersionHeaders(sw);
        if (arguments.CheckLatest) WriteVersionHeaders(sw);
        sw.WriteLine("            </tr>");
        sw.WriteLine("        </thead>");
        sw.WriteLine("        <tbody>");

        foreach (var package in included)
        {
            var resolved = package.ResolvedVersion;
            var isVulnerable = !string.IsNullOrWhiteSpace(resolved?.Vulnerabilities);
            var isDeprecated = !string.IsNullOrWhiteSpace(resolved?.Deprecated);
            var isOutdated =
                (arguments.CheckLatest && package.LatestVersion?.Version != null && !string.Equals(resolved?.Version, package.LatestVersion.Version, StringComparison.OrdinalIgnoreCase)) ||
                (arguments.CheckLatestMinor && package.LatestMinorVersion?.Version != null && !string.Equals(resolved?.Version, package.LatestMinorVersion.Version, StringComparison.OrdinalIgnoreCase)) ||
                (arguments.CheckLatestPatch && package.LatestPatchVersion?.Version != null && !string.Equals(resolved?.Version, package.LatestPatchVersion.Version, StringComparison.OrdinalIgnoreCase));

            var statusBadge = isVulnerable
                ? "<span class=\"badge badge-danger\">Vulnerable</span>"
                : isDeprecated
                    ? "<span class=\"badge badge-warn\">Deprecated</span>"
                    : isOutdated
                        ? "<span class=\"badge badge-warn\">Update</span>"
                        : "<span class=\"badge badge-ok\">OK</span>";

            var currentVersionClass = isVulnerable ? "version version-vulnerable"
                : isDeprecated ? "version version-deprecated"
                : "version";

            var resolvedVersionLink = FormatVersionLink(resolved?.Version, resolved?.Url);
            var licenseHtml = FormatLicenseHtml(resolved?.License);
            var publishedDateHtml = WebUtility.HtmlEncode(resolved?.PublishedDate ?? "N/A");
            var deprecatedHtml = FormatDeprecatedHtml(resolved?.Deprecated);
            var vulnerabilitiesHtml = FormatVulnerabilitiesHtml(resolved?.Vulnerabilities);

            sw.WriteLine($"            <tr data-vulnerable=\"{(isVulnerable ? "1" : "0")}\" data-deprecated=\"{(isDeprecated ? "1" : "0")}\" data-outdated=\"{(isOutdated ? "1" : "0")}\">");
            sw.WriteLine($"                <td class=\"package-name\">{WebUtility.HtmlEncode(package.Name)}</td>");
            sw.WriteLine($"                <td class=\"version\">{WebUtility.HtmlEncode(package.Version ?? "N/A")}</td>");
            sw.WriteLine($"                <td>{statusBadge}</td>");
            sw.WriteLine($"                <td class=\"{currentVersionClass}\">{resolvedVersionLink}</td>");
            sw.WriteLine($"                <td class=\"license\">{licenseHtml}</td>");
            sw.WriteLine($"                <td class=\"published-date\">{publishedDateHtml}</td>");
            sw.WriteLine($"                <td class=\"deprecated\">{deprecatedHtml}</td>");
            sw.WriteLine($"                <td class=\"vulnerable\">{vulnerabilitiesHtml}</td>");

            if (arguments.CheckLatestPatch)
                WriteVersionCells(sw, package.LatestPatchVersion, resolved, highlightDiff: false);
            if (arguments.CheckLatestMinor)
                WriteVersionCells(sw, package.LatestMinorVersion, resolved, highlightDiff: false);
            if (arguments.CheckLatest)
                WriteVersionCells(sw, package.LatestVersion, resolved, highlightDiff: true);

            sw.WriteLine($"                <td class=\"projects\">{WebUtility.HtmlEncode(package.Projects)}</td>");
            sw.WriteLine("            </tr>");
        }

        sw.WriteLine("        </tbody>");
        sw.WriteLine("    </table>");
        sw.WriteLine("    <div id=\"emptyState\" class=\"empty-state\">No packages match your current filter.</div>");
        sw.WriteLine("    </div>");
        sw.WriteLine("    <footer><span>CheckDependencies Report Dashboard</span><span>100% self-contained &middot; zero external requests</span></footer>");
        sw.WriteLine("</div>");
        sw.WriteLine("<script>");
        sw.WriteLine("(() => {");
        sw.WriteLine("    const search = document.getElementById('searchInput');");
        sw.WriteLine("    const buttons = document.querySelectorAll('.filter-btn');");
        sw.WriteLine("    const rows = Array.from(document.querySelectorAll('#packagesTable tbody tr'));");
        sw.WriteLine("    const empty = document.getElementById('emptyState');");
        sw.WriteLine("    let activeFilter = 'all';");
        sw.WriteLine("    function applyFilters() {");
        sw.WriteLine("        const q = search.value.trim().toLowerCase();");
        sw.WriteLine("        let visible = 0;");
        sw.WriteLine("        rows.forEach(row => {");
        sw.WriteLine("            const matchesFilter = activeFilter === 'all' || row.dataset[activeFilter] === '1';");
        sw.WriteLine("            const matchesText = !q || row.textContent.toLowerCase().includes(q);");
        sw.WriteLine("            const show = matchesFilter && matchesText;");
        sw.WriteLine("            row.style.display = show ? '' : 'none';");
        sw.WriteLine("            if (show) visible++;");
        sw.WriteLine("        });");
        sw.WriteLine("        empty.style.display = visible === 0 ? 'block' : 'none';");
        sw.WriteLine("    }");
        sw.WriteLine("    search.addEventListener('input', applyFilters);");
        sw.WriteLine("    buttons.forEach(btn => btn.addEventListener('click', () => {");
        sw.WriteLine("        buttons.forEach(b => b.classList.remove('active'));");
        sw.WriteLine("        btn.classList.add('active');");
        sw.WriteLine("        activeFilter = btn.dataset.filter;");
        sw.WriteLine("        applyFilters();");
        sw.WriteLine("    }));");
        sw.WriteLine("})();");
        sw.WriteLine("</script>");
        sw.WriteLine("</body>");
        sw.WriteLine("</html>");
    }

    private static void WriteVersionHeaders(StreamWriter sw)
    {
        sw.WriteLine("                <th>Version</th>");
        sw.WriteLine("                <th>License</th>");
        sw.WriteLine("                <th>Published Date</th>");
        sw.WriteLine("                <th>Deprecated</th>");
        sw.WriteLine("                <th>Vulnerable</th>");
    }

    private static void WriteVersionCells(StreamWriter sw, VersionEntry? entry, VersionEntry? baseline, bool highlightDiff)
    {
        var versionHtml = FormatVersionLink(entry?.Version, entry?.Url);
        var licenseHtml = FormatLicenseHtml(entry?.License);
        var publishedDateHtml = WebUtility.HtmlEncode(entry?.PublishedDate ?? "N/A");
        var deprecatedHtml = FormatDeprecatedHtml(entry?.Deprecated);
        var vulnerabilitiesHtml = FormatVulnerabilitiesHtml(entry?.Vulnerabilities);

        if (highlightDiff && entry != null && baseline != null)
        {
            if (!string.Equals(baseline.Version, entry.Version, StringComparison.OrdinalIgnoreCase))
                versionHtml = $"<strong>{versionHtml}</strong>";
            if (!string.Equals(baseline.License, entry.License, StringComparison.OrdinalIgnoreCase))
                licenseHtml = $"<strong>{licenseHtml}</strong>";
            if (!string.Equals(baseline.PublishedDate, entry.PublishedDate, StringComparison.OrdinalIgnoreCase))
                publishedDateHtml = $"<strong>{publishedDateHtml}</strong>";
        }

        var versionClass = !string.IsNullOrWhiteSpace(entry?.Vulnerabilities) ? "version version-vulnerable"
            : !string.IsNullOrWhiteSpace(entry?.Deprecated) ? "version version-deprecated"
            : "version";

        sw.WriteLine($"                <td class=\"{versionClass}\">{versionHtml}</td>");
        sw.WriteLine($"                <td class=\"license\">{licenseHtml}</td>");
        sw.WriteLine($"                <td class=\"published-date\">{publishedDateHtml}</td>");
        sw.WriteLine($"                <td class=\"deprecated\">{deprecatedHtml}</td>");
        sw.WriteLine($"                <td class=\"vulnerable\">{vulnerabilitiesHtml}</td>");
    }

    private static string FormatVersionLink(string? version, string? url)
    {
        var encodedVersion = WebUtility.HtmlEncode(version ?? "N/A");
        if (string.IsNullOrWhiteSpace(url))
            return encodedVersion;

        return $"<a href=\"{WebUtility.HtmlEncode(url)}\" target=\"_blank\" rel=\"noopener noreferrer\">{encodedVersion}</a>";
    }

    private static string FormatLicenseHtml(string? license)
    {
        if (string.IsNullOrWhiteSpace(license))
            return "N/A";

        if (license.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            license.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return $"<a href=\"{WebUtility.HtmlEncode(license)}\" target=\"_blank\" rel=\"noopener noreferrer\">View License</a>";
        }

        return WebUtility.HtmlEncode(license);
    }

    private static string FormatDeprecatedHtml(string? deprecated)
    {
        if (string.IsNullOrWhiteSpace(deprecated))
            return "";

        var encoded = WebUtility.HtmlEncode(deprecated);
        return $"<span class=\"icon-deprecated\" title=\"{encoded}\">&#9888;&#65039;</span>";
    }

    private static string FormatVulnerabilitiesHtml(string? vulnerabilities)
    {
        if (string.IsNullOrWhiteSpace(vulnerabilities))
            return "";

        var encoded = WebUtility.HtmlEncode(vulnerabilities);
        return $"<span class=\"icon-vulnerable\" title=\"{encoded}\">&#128680;</span>";
    }
}
