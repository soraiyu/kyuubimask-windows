namespace KyuubiMask.Windows;

/// <summary>Per-user data locations: %APPDATA%\KyuubiMask\</summary>
internal static class AppPaths
{
    public static string DataDir =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "KyuubiMask");

    public static string SettingsFile => Path.Combine(DataDir, "settings.json");
    public static string BannerBackupFile => Path.Combine(DataDir, "banner-backup.json");
    public static string BannerRestoreRegFile => Path.Combine(DataDir, "banner-restore.reg");

    public static void EnsureDataDir() => Directory.CreateDirectory(DataDir);
}
