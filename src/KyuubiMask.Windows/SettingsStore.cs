using System.Text.Json;
using KyuubiMask.Core;

namespace KyuubiMask.Windows;

internal static class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static Settings Load()
    {
        try
        {
            if (File.Exists(AppPaths.SettingsFile))
            {
                var json = File.ReadAllText(AppPaths.SettingsFile);
                var settings = JsonSerializer.Deserialize<Settings>(json);
                if (settings != null)
                {
                    if (string.IsNullOrWhiteSpace(settings.MaskText))
                        settings.MaskText = L.DefaultMaskText;
                    return settings.Normalized();
                }
            }
        }
        catch
        {
            // Corrupt settings fall back to defaults; masking stays on.
        }
        // Fresh install (or corrupt settings): default mask text
        // follows the UI language.
        return new Settings { MaskText = L.DefaultMaskText };
    }

    public static void Save(Settings settings)
    {
        AppPaths.EnsureDataDir();
        File.WriteAllText(
            AppPaths.SettingsFile,
            JsonSerializer.Serialize(settings.Normalized(), JsonOptions));
    }
}
