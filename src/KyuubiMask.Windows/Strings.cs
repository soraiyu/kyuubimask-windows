using System.Globalization;

namespace KyuubiMask.Windows;

/// <summary>
/// UI strings. The language follows the Windows display language:
/// Japanese, Simplified Chinese, Traditional Chinese, or Korean,
/// with English for everything else. A plain table is enough for
/// this small UI; add a column here when another language is needed.
/// The Chinese and Korean texts are AI-generated and not
/// native-speaker verified, matching the Android version's stance.
/// </summary>
internal static class L
{
    private enum Lang { Ja, En, ZhHans, ZhHant, Ko }

    private static Lang Current { get; } = Detect(CultureInfo.CurrentUICulture.Name);

    private static Lang Detect(string cultureName)
    {
        if (cultureName.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            return Lang.Ja;
        if (cultureName.StartsWith("ko", StringComparison.OrdinalIgnoreCase))
            return Lang.Ko;
        if (cultureName.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
        {
            // zh-Hant / zh-TW / zh-HK / zh-MO are Traditional;
            // zh-Hans / zh-CN / zh-SG and bare zh are Simplified.
            var traditional =
                cultureName.Contains("Hant", StringComparison.OrdinalIgnoreCase) ||
                cultureName.Contains("-TW", StringComparison.OrdinalIgnoreCase) ||
                cultureName.Contains("-HK", StringComparison.OrdinalIgnoreCase) ||
                cultureName.Contains("-MO", StringComparison.OrdinalIgnoreCase);
            return traditional ? Lang.ZhHant : Lang.ZhHans;
        }
        return Lang.En;
    }

    private static string Pick(string ja, string en, string zhHans, string zhHant, string ko) =>
        Current switch
        {
            Lang.Ja => ja,
            Lang.ZhHans => zhHans,
            Lang.ZhHant => zhHant,
            Lang.Ko => ko,
            _ => en,
        };

    /// <summary>
    /// Default mask text for a fresh install, in the UI language.
    /// Matches the Android version's masked_text per locale.
    /// Existing settings files keep whatever text they already hold.
    /// </summary>
    public static string DefaultMaskText => Pick(
        "新しい通知", "New notification", "新通知", "新通知", "새 알림");

    // Tray menu
    public static string MaskMode => Pick(
        "マスクモード", "Mask mode", "遮罩模式", "遮罩模式", "마스크 모드");
    public static string StartWithWindows => Pick(
        "Windows起動時に開始", "Start with Windows",
        "随 Windows 启动", "隨 Windows 啟動", "Windows 시작 시 실행");
    public static string RequestAccess => Pick(
        "通知アクセスを許可…", "Request notification access",
        "授予通知访问权限…", "授予通知存取權限…", "알림 접근 허용…");
    public static string OpenPrivacySettings => Pick(
        "プライバシー設定を開く", "Open privacy settings",
        "打开隐私设置", "開啟隱私權設定", "개인정보 설정 열기");
    public static string SettingsMenu => Pick(
        "設定…", "Settings…", "设置…", "設定…", "설정…");
    public static string ShowFirstRunGuide => Pick(
        "初回案内をもう一度見る", "Show the welcome guide again",
        "再次查看欢迎指南", "再次查看歡迎指南", "환영 안내 다시 보기");
    public static string Exit => Pick(
        "終了", "Exit", "退出", "結束", "종료");
    public static string TrayMasking => Pick(
        "KyuubiMask（マスク中）", "KyuubiMask (masking)",
        "KyuubiMask（遮罩中）", "KyuubiMask（遮罩中）", "KyuubiMask (마스킹 중)");
    public static string TrayOff => Pick(
        "KyuubiMask（オフ）", "KyuubiMask (off)",
        "KyuubiMask（已关闭）", "KyuubiMask（已關閉）", "KyuubiMask (꺼짐)");

    // Consent messages
    public static string AccessGranted => Pick(
        "通知アクセスが許可されました。",
        "Notification access granted.",
        "已授予通知访问权限。",
        "已授予通知存取權限。",
        "알림 접근이 허용되었습니다.");
    public static string AccessDenied => Pick(
        "通知アクセスが許可されていません。プライバシー設定を開いて許可してください。",
        "Notification access denied. Open privacy settings to allow it.",
        "通知访问权限未获允许。请打开隐私设置并允许。",
        "通知存取權限未獲允許。請開啟隱私權設定並允許。",
        "알림 접근이 허용되지 않았습니다. 개인정보 설정을 열어 허용해 주세요.");
    public static string AccessUnspecified => Pick(
        "通知アクセスはまだ設定されていません。",
        "Notification access not specified yet.",
        "尚未设置通知访问权限。",
        "尚未設定通知存取權限。",
        "알림 접근이 아직 설정되지 않았습니다.");

    // First-run guide
    public static string FirstRunTitle => Pick(
        "KyuubiMask へようこそ", "Welcome to KyuubiMask",
        "欢迎使用 KyuubiMask", "歡迎使用 KyuubiMask",
        "KyuubiMask에 오신 것을 환영합니다");
    public static string FirstRunBody => Pick(
        "KyuubiMask は通知の内容を隠して「新しい通知」とだけ表示します。\n\n" +
        "そのためには、Windows の通知へのアクセス許可が必要です。" +
        "通知の件名や本文を読むことはありません。到着したことだけを検知します。\n\n" +
        "今すぐ許可しますか？（後からトレイメニューでも許可できます）",
        "KyuubiMask hides notification content and shows only \"New notification\".\n\n" +
        "To do that, it needs permission to access Windows notifications. " +
        "It never reads notification titles or bodies; it only detects that one arrived.\n\n" +
        "Allow access now? (You can also allow it later from the tray menu.)",
        "KyuubiMask 会隐藏通知内容，只显示“新通知”。\n\n" +
        "为此需要 Windows 通知的访问权限。" +
        "它不会读取通知的标题或正文，只检测通知的到达。\n\n" +
        "现在允许吗？（之后也可以从托盘菜单允许。）",
        "KyuubiMask 會隱藏通知內容，只顯示「新通知」。\n\n" +
        "為此需要 Windows 通知的存取權限。" +
        "它不會讀取通知的標題或內文，只會偵測通知的到達。\n\n" +
        "現在允許嗎？（之後也可以從系統匣選單允許。）",
        "KyuubiMask는 알림 내용을 숨기고 \"새 알림\"이라고만 표시합니다.\n\n" +
        "이를 위해 Windows 알림에 대한 접근 권한이 필요합니다. " +
        "알림 제목이나 본문은 읽지 않고, 도착 사실만 감지합니다.\n\n" +
        "지금 허용하시겠습니까? (나중에 트레이 메뉴에서도 허용할 수 있습니다.)");

    // Startup task messages
    public static string StartupDisabledByUser => Pick(
        "自動起動は Windows の設定で無効にされています。" +
        "設定 → アプリ → スタートアップ で KyuubiMask をオンにしてください。",
        "Start with Windows is turned off in Windows settings. " +
        "Turn KyuubiMask on under Settings → Apps → Startup.",
        "自动启动已在 Windows 设置中被禁用。" +
        "请在“设置 → 应用 → 启动”中打开 KyuubiMask。",
        "自動啟動已在 Windows 設定中停用。" +
        "請在「設定 → 應用程式 → 啟動」中開啟 KyuubiMask。",
        "자동 실행이 Windows 설정에서 꺼져 있습니다. " +
        "설정 → 앱 → 시작 프로그램에서 KyuubiMask를 켜 주세요.");
    public static string StartupUnavailable => Pick(
        "この環境では自動起動を設定できませんでした。",
        "Start with Windows could not be configured in this environment.",
        "无法在此环境中配置随 Windows 启动。",
        "無法在此環境中設定隨 Windows 啟動。",
        "이 환경에서는 자동 실행을 설정할 수 없었습니다.");

    // Settings form
    public static string SettingsTitle => Pick(
        "KyuubiMask の設定", "KyuubiMask settings",
        "KyuubiMask 设置", "KyuubiMask 設定", "KyuubiMask 설정");
    public static string MaskTextLabel => Pick(
        "マスク表示テキスト", "Mask text",
        "遮罩显示文本", "遮罩顯示文字", "마스크 표시 텍스트");
    public static string ShowAppName => Pick(
        "アプリ名も表示する", "Show app name",
        "同时显示应用名称", "同時顯示應用程式名稱", "앱 이름도 표시");
    public static string MaskCritical => Pick(
        "重要な通知もマスクする", "Mask critical notifications too",
        "也遮罩重要通知", "也遮罩重要通知", "중요한 알림도 마스크");
    public static string OverlaySecondsLabel => Pick(
        "表示秒数", "Overlay seconds",
        "显示秒数", "顯示秒數", "표시 시간(초)");
    public static string Cancel => Pick(
        "キャンセル", "Cancel", "取消", "取消", "취소");
}
