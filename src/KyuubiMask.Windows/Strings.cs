using System.Globalization;

namespace KyuubiMask.Windows;

/// <summary>
/// UI strings. Japanese when the system UI language is Japanese,
/// English otherwise. A plain table is enough for this small UI;
/// add a column here when another language is needed.
/// </summary>
internal static class L
{
    public static bool IsJapanese { get; } =
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja";

    private static string Pick(string ja, string en) => IsJapanese ? ja : en;

    // Tray menu
    public static string MaskMode => Pick("マスクモード", "Mask mode");
    public static string StartWithWindows => Pick("Windows起動時に開始", "Start with Windows");
    public static string RequestAccess => Pick("通知アクセスを許可…", "Request notification access");
    public static string OpenPrivacySettings => Pick("プライバシー設定を開く", "Open privacy settings");
    public static string SettingsMenu => Pick("設定…", "Settings…");
    public static string ShowFirstRunGuide => Pick("初回案内をもう一度見る", "Show the welcome guide again");
    public static string Exit => Pick("終了", "Exit");
    public static string TrayMasking => Pick("KyuubiMask（マスク中）", "KyuubiMask (masking)");
    public static string TrayOff => Pick("KyuubiMask（オフ）", "KyuubiMask (off)");

    // Consent messages
    public static string AccessGranted => Pick(
        "通知アクセスが許可されました。",
        "Notification access granted.");
    public static string AccessDenied => Pick(
        "通知アクセスが許可されていません。プライバシー設定を開いて許可してください。",
        "Notification access denied. Open privacy settings to allow it.");
    public static string AccessUnspecified => Pick(
        "通知アクセスはまだ設定されていません。",
        "Notification access not specified yet.");

    // First-run guide
    public static string FirstRunTitle => Pick("KyuubiMask へようこそ", "Welcome to KyuubiMask");
    public static string FirstRunBody => Pick(
        "KyuubiMask は通知の内容を隠して「新しい通知」とだけ表示します。\n\n" +
        "そのためには、Windows の通知へのアクセス許可が必要です。" +
        "通知の件名や本文を読むことはありません。到着したことだけを検知します。\n\n" +
        "今すぐ許可しますか？（後からトレイメニューでも許可できます）",
        "KyuubiMask hides notification content and shows only \"New notification\".\n\n" +
        "To do that, it needs permission to access Windows notifications. " +
        "It never reads notification titles or bodies; it only detects that one arrived.\n\n" +
        "Allow access now? (You can also allow it later from the tray menu.)");

    // Startup task messages
    public static string StartupDisabledByUser => Pick(
        "自動起動は Windows の設定で無効にされています。" +
        "設定 → アプリ → スタートアップ で KyuubiMask をオンにしてください。",
        "Start with Windows is turned off in Windows settings. " +
        "Turn KyuubiMask on under Settings → Apps → Startup.");
    public static string StartupUnavailable => Pick(
        "この環境では自動起動を設定できませんでした。",
        "Start with Windows could not be configured in this environment.");

    // Settings form
    public static string SettingsTitle => Pick("KyuubiMask の設定", "KyuubiMask settings");
    public static string MaskTextLabel => Pick("マスク表示テキスト", "Mask text");
    public static string ShowAppName => Pick("アプリ名も表示する", "Show app name");
    public static string MaskCritical => Pick("重要な通知もマスクする", "Mask critical notifications too");
    public static string OverlaySecondsLabel => Pick("表示秒数", "Overlay seconds");
    public static string Cancel => Pick("キャンセル", "Cancel");
}
