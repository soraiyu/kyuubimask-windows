namespace KyuubiMask.Core;

/// <summary>What the watcher learned about an incoming notification.</summary>
public sealed record IncomingNotification(
    string AppUserModelId,
    string AppName,
    bool IsCritical = false);

/// <summary>Pure decision logic: should this notification be masked, and what shows?</summary>
public static class MaskDecision
{
    public static bool ShouldMask(Settings settings, IncomingNotification notification)
    {
        if (!settings.MaskEnabled) return false;
        if (notification.IsCritical && !settings.MaskCritical) return false;
        return true;
    }

    /// <summary>Lines for the overlay. Never includes title or body.</summary>
    public static IReadOnlyList<string> OverlayLines(Settings settings, IncomingNotification notification)
    {
        var lines = new List<string> { settings.MaskText };
        if (settings.ShowAppName && !string.IsNullOrWhiteSpace(notification.AppName))
            lines.Add(notification.AppName);
        return lines;
    }
}
