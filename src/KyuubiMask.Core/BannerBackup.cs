namespace KyuubiMask.Core;

/// <summary>
/// Original ShowBanner state for one app, captured before we change it.
/// OriginalValue is null when the registry value did not exist at all;
/// restoring then means deleting the value we created.
/// </summary>
public sealed record BannerEntry(string AppUserModelId, int? OriginalValue);

/// <summary>
/// Pure planning for banner suppression and restoration.
///
/// Rules (following the approach documented for Polynya):
/// - Apps whose banner is already off (ShowBanner == 0) are left
///   completely alone and never enter the backup.
/// - Everything else is backed up first, then set to 0.
/// - Restore puts back exactly what was there, including "no value".
/// </summary>
public static class BannerPlan
{
    /// <summary>
    /// Given current ShowBanner values per AUMID (null = value absent),
    /// returns the backup entries for the apps we are about to change.
    /// </summary>
    public static IReadOnlyList<BannerEntry> PlanSuppression(
        IEnumerable<KeyValuePair<string, int?>> currentValues)
    {
        var entries = new List<BannerEntry>();
        foreach (var (aumid, value) in currentValues)
        {
            if (string.IsNullOrWhiteSpace(aumid)) continue;
            if (value == 0) continue; // already off: not ours to touch
            entries.Add(new BannerEntry(aumid, value));
        }
        return entries;
    }

    /// <summary>Merges newly discovered apps into an existing backup.</summary>
    public static IReadOnlyList<BannerEntry> Merge(
        IEnumerable<BannerEntry> existing,
        IEnumerable<BannerEntry> additions)
    {
        var byAumid = new Dictionary<string, BannerEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in existing) byAumid[entry.AppUserModelId] = entry;
        foreach (var entry in additions)
            byAumid.TryAdd(entry.AppUserModelId, entry); // first capture wins
        return byAumid.Values.ToList();
    }
}
