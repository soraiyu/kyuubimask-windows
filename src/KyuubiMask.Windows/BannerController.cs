using System.Text;
using System.Text.Json;
using KyuubiMask.Core;
using Microsoft.Win32;

namespace KyuubiMask.Windows;

/// <summary>
/// Suppresses toast banners via the per-app ShowBanner registry value
/// (HKCU\...\Notifications\Settings\&lt;AUMID&gt;), the same setting as
/// "Show notification banners" in Windows Settings. There is no
/// official API for this; the value is what the settings UI writes.
///
/// Restoration layers, after Polynya's documented approach:
/// 1. Normal exit / mask off: restore from the JSON backup.
/// 2. Crash: the backup file remains; next startup restores it first.
/// 3. Power loss: a RunOnce entry imports a .reg file that puts the
///    original values back at next sign-in.
/// Apps whose banners were already off are never touched.
/// </summary>
internal sealed class BannerController
{
    private const string SettingsKeyPath =
        @"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings";
    private const string RunOnceKeyPath =
        @"Software\Microsoft\Windows\CurrentVersion\RunOnce";
    private const string RunOnceValueName = "KyuubiMaskBannerRestore";

    private List<BannerEntry> _backup = new();

    public bool IsApplied => _backup.Count > 0;

    /// <summary>Restores a leftover backup from a previous crashed session.</summary>
    public void RecoverStaleBackup()
    {
        var stale = LoadBackupFile();
        if (stale.Count == 0) return;
        RestoreEntries(stale);
        ClearBackupArtifacts();
    }

    /// <summary>Backs up and switches off banners for all known apps.</summary>
    public void ApplyAll()
    {
        var current = ReadCurrentValues();
        _backup = BannerPlan.Merge(_backup, BannerPlan.PlanSuppression(current)).ToList();
        PersistBackup();
        foreach (var entry in _backup)
            WriteShowBanner(entry.AppUserModelId, 0);
    }

    /// <summary>
    /// Suppresses one newly seen app (its first banner may already have
    /// shown; this covers the second notification onwards).
    /// </summary>
    public void ApplyTo(string appUserModelId)
    {
        if (string.IsNullOrWhiteSpace(appUserModelId)) return;
        var current = new Dictionary<string, int?>
        {
            [appUserModelId] = ReadShowBanner(appUserModelId),
        };
        var additions = BannerPlan.PlanSuppression(current);
        if (additions.Count == 0) return;
        _backup = BannerPlan.Merge(_backup, additions).ToList();
        PersistBackup();
        WriteShowBanner(appUserModelId, 0);
    }

    /// <summary>Restores every backed-up value and clears the insurance.</summary>
    public void RestoreAll()
    {
        RestoreEntries(_backup);
        _backup = new List<BannerEntry>();
        ClearBackupArtifacts();
    }

    private static Dictionary<string, int?> ReadCurrentValues()
    {
        var values = new Dictionary<string, int?>();
        using var key = Registry.CurrentUser.OpenSubKey(SettingsKeyPath);
        if (key == null) return values;
        foreach (var aumid in key.GetSubKeyNames())
            values[aumid] = ReadShowBanner(aumid);
        return values;
    }

    private static int? ReadShowBanner(string aumid)
    {
        using var key = Registry.CurrentUser.OpenSubKey($@"{SettingsKeyPath}\{aumid}");
        return key?.GetValue("ShowBanner") as int?;
    }

    private static void WriteShowBanner(string aumid, int value)
    {
        using var key = Registry.CurrentUser.CreateSubKey($@"{SettingsKeyPath}\{aumid}");
        key?.SetValue("ShowBanner", value, RegistryValueKind.DWord);
    }

    private static void RestoreEntries(IEnumerable<BannerEntry> entries)
    {
        foreach (var entry in entries)
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                $@"{SettingsKeyPath}\{entry.AppUserModelId}", writable: true);
            if (key == null) continue;
            if (entry.OriginalValue is int original)
                key.SetValue("ShowBanner", original, RegistryValueKind.DWord);
            else
                key.DeleteValue("ShowBanner", throwOnMissingValue: false);
        }
    }

    private void PersistBackup()
    {
        AppPaths.EnsureDataDir();
        File.WriteAllText(
            AppPaths.BannerBackupFile,
            JsonSerializer.Serialize(_backup, new JsonSerializerOptions { WriteIndented = true }));
        WriteRestoreRegFile();
        using var runOnce = Registry.CurrentUser.CreateSubKey(RunOnceKeyPath);
        runOnce?.SetValue(
            RunOnceValueName,
            $"reg import \"{AppPaths.BannerRestoreRegFile}\"",
            RegistryValueKind.String);
    }

    private void WriteRestoreRegFile()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Windows Registry Editor Version 5.00");
        foreach (var entry in _backup)
        {
            sb.AppendLine();
            sb.AppendLine($@"[HKEY_CURRENT_USER\{SettingsKeyPath}\{entry.AppUserModelId}]");
            sb.AppendLine(entry.OriginalValue is int original
                ? $"\"ShowBanner\"=dword:{original:x8}"
                : "\"ShowBanner\"=-");
        }
        File.WriteAllText(AppPaths.BannerRestoreRegFile, sb.ToString(), Encoding.Unicode);
    }

    private static List<BannerEntry> LoadBackupFile()
    {
        try
        {
            if (!File.Exists(AppPaths.BannerBackupFile)) return new List<BannerEntry>();
            var json = File.ReadAllText(AppPaths.BannerBackupFile);
            return JsonSerializer.Deserialize<List<BannerEntry>>(json) ?? new List<BannerEntry>();
        }
        catch
        {
            return new List<BannerEntry>();
        }
    }

    private static void ClearBackupArtifacts()
    {
        try { File.Delete(AppPaths.BannerBackupFile); } catch { /* best effort */ }
        try { File.Delete(AppPaths.BannerRestoreRegFile); } catch { /* best effort */ }
        try
        {
            using var runOnce = Registry.CurrentUser.OpenSubKey(RunOnceKeyPath, writable: true);
            runOnce?.DeleteValue(RunOnceValueName, throwOnMissingValue: false);
        }
        catch { /* best effort */ }
    }
}
