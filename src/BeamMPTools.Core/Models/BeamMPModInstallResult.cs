namespace BeamMPTools.Core.Models;

public sealed record BeamMPModInstallResult(
    bool Success,
    string? Version,
    string? InstalledFilePath,
    bool AlreadyCurrent,
    string? ErrorMessage)
{
    public static BeamMPModInstallResult Failed(string message) =>
        new(false, null, null, false, message);
}
