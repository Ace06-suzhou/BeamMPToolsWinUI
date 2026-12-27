using System.Text.RegularExpressions;
using BeamMPTools.Core.Models;

namespace BeamMPTools.Core.Detection;

/// <summary>
/// Resolves the BeamNG user-folder base path using the same Windows precedence
/// used by BeamMP Launcher: game startup.ini, BeamNG.drive.ini, then default.
/// BeamMP Launcher appends "current" to this base path.
/// </summary>
public sealed class BeamNGUserFolderDetector
{
    private static readonly Regex UserFolderRegex = new(
        @"^\s*userFolder\s*=\s*(?<value>.*?)\s*$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

    public BeamNGUserFolderDetectionResult Detect(string? beamNGInstallDirectory)
    {
        string? startupUserPath = TryReadStartupIniUserPath(beamNGInstallDirectory);
        if (TryResolveExistingDirectory(startupUserPath, beamNGInstallDirectory, out string? startupBasePath))
        {
            return new BeamNGUserFolderDetectionResult(
                startupBasePath!,
                "游戏目录 startup.ini",
                IsFallback: false);
        }

        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string beamNGDataDirectory = Path.Combine(localAppData, "BeamNG");
        string beamNGIniPath = Path.Combine(beamNGDataDirectory, "BeamNG.drive.ini");

        string? configuredUserFolder = TryReadBeamNGIniUserFolder(beamNGIniPath);
        if (TryResolveExistingDirectory(configuredUserFolder, beamNGDataDirectory, out string? configuredBasePath))
        {
            return new BeamNGUserFolderDetectionResult(
                configuredBasePath!,
                "BeamNG.drive.ini",
                IsFallback: false);
        }

        string defaultBasePath = Path.Combine(beamNGDataDirectory, "BeamNG.drive");
        return new BeamNGUserFolderDetectionResult(
            Path.GetFullPath(defaultBasePath),
            "默认位置",
            IsFallback: true);
    }

    private static string? TryReadStartupIniUserPath(string? gameInstallDirectory)
    {
        if (string.IsNullOrWhiteSpace(gameInstallDirectory))
            return null;

        string startupIniPath = Path.Combine(gameInstallDirectory, "startup.ini");
        if (!File.Exists(startupIniPath))
            return null;

        try
        {
            bool inFilesystemSection = false;

            foreach (string rawLine in File.ReadLines(startupIniPath))
            {
                string line = rawLine.Trim();

                if (line.Length == 0 || line.StartsWith(';') || line.StartsWith('#'))
                    continue;

                if (line.StartsWith('[') && line.EndsWith(']'))
                {
                    inFilesystemSection = string.Equals(
                        line[1..^1].Trim(),
                        "filesystem",
                        StringComparison.OrdinalIgnoreCase);
                    continue;
                }

                if (!inFilesystemSection)
                    continue;

                int separator = line.IndexOf('=');
                if (separator <= 0)
                    continue;

                string key = line[..separator].Trim();
                if (!string.Equals(key, "UserPath", StringComparison.OrdinalIgnoreCase))
                    continue;

                return Unquote(line[(separator + 1)..].Trim());
            }
        }
        catch
        {
            // Continue with BeamNG.drive.ini and the default path.
        }

        return null;
    }

    private static string? TryReadBeamNGIniUserFolder(string iniPath)
    {
        if (!File.Exists(iniPath))
            return null;

        try
        {
            string contents = File.ReadAllText(iniPath);
            Match match = UserFolderRegex.Match(contents);
            return match.Success ? Unquote(match.Groups["value"].Value.Trim()) : null;
        }
        catch
        {
            return null;
        }
    }

    private static string Unquote(string value)
    {
        if (value.Length >= 2 &&
            ((value[0] == '"' && value[^1] == '"') ||
             (value[0] == '\'' && value[^1] == '\'')))
        {
            return value[1..^1].Trim();
        }

        return value.Trim();
    }

    private static bool TryResolveExistingDirectory(
        string? configuredPath,
        string? relativeBaseDirectory,
        out string? resolvedPath)
    {
        resolvedPath = null;

        if (string.IsNullOrWhiteSpace(configuredPath))
            return false;

        try
        {
            string expandedPath = Environment.ExpandEnvironmentVariables(configuredPath.Trim());
            string candidate = Path.IsPathRooted(expandedPath)
                ? Path.GetFullPath(expandedPath)
                : Path.GetFullPath(expandedPath, relativeBaseDirectory ?? Environment.CurrentDirectory);

            if (!Directory.Exists(candidate))
                return false;

            resolvedPath = candidate;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
