# Check Dependencies

[![CI](https://github.com/birthdates/CheckDependencies/actions/workflows/ci.yml/badge.svg)](https://github.com/birthdates/CheckDependencies/actions/workflows/ci.yml)
[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/)

An enhanced fork of [phongnguyend/CheckDependencies](https://github.com/phongnguyend/CheckDependencies): a collection of .NET CLI and MCP (Model Context Protocol) tools to scan direct and transitive NuGet and npm package dependencies for licenses, deprecation, and vulnerabilities, and generate interactive reports.

![Interactive Dependency Dashboard Preview](docs/dashboard-preview.svg)

## What's Improved in This Fork

- **Interactive Dark-Mode HTML Dashboard** (`HtmlReportGenerator.cs`): Self-contained HTML reports with KPI summary cards (Total Packages, Vulnerable, Deprecated, Updates Available, Unique Licenses), live search, status filter chips, and status badges — zero external CDN requests.
- **Structured JSON Report Format** (`JsonReportGenerator.cs`): Added `--report-type json` for CI/CD pipelines and automated policy checks, with summary metrics and full version metadata.
- **Security & Bug Fixes**:
  - Fixed unencoded URL attribute injection (XSS) in `HtmlReportGenerator.cs` and added `rel="noopener noreferrer"` to external links.
  - Fixed potential `NullReferenceException` when `LatestVersion` or `ResolvedVersion` metadata is missing.
  - Fixed `ArgumentOutOfRangeException` in `CommandLineParser.RemoveQuotes` for single-character quote inputs.
  - Renamed misspelled `NpmPackgeResolver.cs` to `NpmPackageResolver.cs`.
- **Developer Experience**:
  - One-command `Makefile` (`make build`, `make test`, `make demo`, `make clean`) with sample demo workspace in `samples/demo-workspace/`.
  - Proper `.gitignore` for .NET, IDE, OS, and generated report artifacts.
  - GitHub Actions CI workflow (`.github/workflows/ci.yml`) building and testing on .NET 10.
  - Additional unit tests for JSON report generation and CLI edge cases (**276 total tests**).

## Quick Start

```bash
# Build in Release mode
make build

# Run all unit tests
make test

# Run against the included sample demo workspace
make demo
```

### Generate Reports Manually

```bash
# Scan a .NET directory and generate CSV, HTML, Markdown, and JSON reports
dotnet run --project src/CheckNugetPackages.DotNetCliTool -- ./samples/demo-workspace --report-type csv html md json --report-directory ./demo-output

# Scan transitive dependencies and check latest versions
dotnet run --project src/CheckNugetPackages.DotNetCliTool -- ./samples/demo-workspace --include-transitive --check-latest --report-type html json
```

## Tools

- **CheckNugetPackages** (`src/CheckNugetPackages*`) — Scans `.csproj`, `packages.config`, and `project.assets.json` for NuGet dependencies.
- **CheckNpmPackages** (`src/CheckNpmPackages*`) — Scans `package.json` and `package-lock.json` for npm dependencies.
- Both tools ship as a **.NET CLI Tool** and a **.NET MCP Tool**.

## License

This fork is licensed under the **GNU General Public License v3.0 (GPL-3.0)** — see [LICENSE](LICENSE).  
Originally created by [phongnguyend](https://github.com/phongnguyend/CheckDependencies) under the MIT License.
