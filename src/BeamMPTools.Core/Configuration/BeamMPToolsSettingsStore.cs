using System.Text.Json;

namespace BeamMPTools.Core.Configuration;

/// <summary>
/// Stores user-selected paths under the current Windows user's LocalAppData.
/// </summary>
public sealed class BeamMPToolsSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public string SettingsPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BeamMPTools",
        "settings.json");

    public BeamMPToolsSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new BeamMPToolsSettings();

            string json = File.ReadAllText(SettingsPath);
            return JsonSerializer.Deserialize<BeamMPToolsSettings>(json, JsonOptions)
                ?? new BeamMPToolsSettings();
        }
        catch
        {
            // A malformed or inaccessible settings file must not prevent startup.
            return new BeamMPToolsSettings();
        }
    }

    public void Save(BeamMPToolsSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        string? directory = Path.GetDirectoryName(SettingsPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException("无法确定设置文件目录。");

        Directory.CreateDirectory(directory);

        string temporaryPath = SettingsPath + ".tmp";
        try
        {
            string json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(temporaryPath, json);

            // The temporary file is in the same directory/volume, so replacement is safe.
            File.Move(temporaryPath, SettingsPath, overwrite: true);
        }
        finally
        {
            try
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
            catch
            {
                // Keep the primary save error, if any.
            }
        }
    }
}
