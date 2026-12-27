namespace BeamMPTools.Core.Models;

/// <summary>
/// Describes the user-folder base path used by BeamMP Launcher.
/// The Launcher appends a "current" directory to this base path.
/// </summary>
public sealed record BeamNGUserFolderDetectionResult(
    string BasePath,
    string Source,
    bool IsFallback);
