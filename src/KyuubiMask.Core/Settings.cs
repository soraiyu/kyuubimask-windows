namespace KyuubiMask.Core;

/// <summary>
/// User settings. Item names mirror the Linux version's config.ini
/// (mask_text / show_app_name / mask_critical) where they apply.
/// </summary>
public sealed class Settings
{
    /// <summary>Mask mode on/off. Defaults to on (fail-safe, like the Linux version).</summary>
    public bool MaskEnabled { get; set; } = true;

    /// <summary>Text shown instead of the notification content.</summary>
    public string MaskText { get; set; } = "新しい通知";

    /// <summary>Also show the sending app's name under the mask text.</summary>
    public bool ShowAppName { get; set; }

    /// <summary>
    /// Mask critical notifications too. Windows toasts have no direct
    /// equivalent of the freedesktop "critical" urgency yet, so nothing
    /// is currently classified as critical; the setting is kept so the
    /// three versions stay aligned.
    /// </summary>
    public bool MaskCritical { get; set; } = true;

    /// <summary>How long the mask overlay stays on screen.</summary>
    public int OverlaySeconds { get; set; } = 5;

    /// <summary>
    /// Whether the first-run guide (notification access explanation)
    /// has been shown. Set after showing it once, and also when access
    /// was already granted before it ever needed to appear.
    /// </summary>
    public bool FirstRunGuideShown { get; set; }

    public Settings Normalized()
    {
        if (string.IsNullOrWhiteSpace(MaskText)) MaskText = "新しい通知";
        OverlaySeconds = Math.Clamp(OverlaySeconds, 1, 60);
        return this;
    }
}
