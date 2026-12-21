using System.Diagnostics;
using KyuubiMask.Core;
using Windows.ApplicationModel;
using Windows.UI.Notifications.Management;

namespace KyuubiMask.Windows;

/// <summary>Tray-resident application context: menu, wiring, lifecycle.</summary>
internal sealed class TrayAppContext : ApplicationContext
{
    private readonly Settings _settings;
    private readonly BannerController _banners = new();
    private readonly NotificationWatcher _watcher = new();
    private readonly MaskOverlay _overlay = new();
    private readonly NotifyIcon _trayIcon;
    private readonly ToolStripMenuItem _maskToggle;
    private readonly ToolStripMenuItem _startupToggle;
    private readonly SynchronizationContext _uiContext;

    public TrayAppContext()
    {
        _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();
        _settings = SettingsStore.Load();

        // Crash recovery first: undo any banner changes a previous
        // session left behind before deciding what to apply now.
        _banners.RecoverStaleBackup();

        _maskToggle = new ToolStripMenuItem(L.MaskMode, null, OnToggleMask)
        {
            Checked = _settings.MaskEnabled,
            CheckOnClick = false,
        };
        _startupToggle = new ToolStripMenuItem(L.StartWithWindows, null, OnToggleStartup)
        {
            CheckOnClick = false,
            // Enabled once the StartupTask state is known; stays
            // disabled when the API is unavailable (no package identity).
            Enabled = false,
        };
        var menu = new ContextMenuStrip();
        menu.Items.Add(_maskToggle);
        menu.Items.Add(_startupToggle);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(L.RequestAccess, null, OnRequestAccess);
        menu.Items.Add(L.OpenPrivacySettings, null, OnOpenPrivacySettings);
        menu.Items.Add(L.SettingsMenu, null, OnOpenSettings);
        menu.Items.Add(L.ShowFirstRunGuide, null, OnShowFirstRunGuide);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(L.Exit, null, OnExit);

        _trayIcon = new NotifyIcon
        {
            Icon = LoadTrayIcon(),
            Text = "KyuubiMask",
            ContextMenuStrip = menu,
            Visible = true,
        };

        _watcher.NotificationArrived += OnNotificationArrived;
        ApplyMaskState();

        // After the message loop is running: reflect the startup-task
        // state in the menu, and show the first-run guide once.
        _uiContext.Post(async _ =>
        {
            await RefreshStartupToggleAsync();
            await ShowFirstRunGuideIfNeededAsync();
        }, null);
    }

    /// <summary>Fox icon from the embedded resource; falls back to the default.</summary>
    private static Icon LoadTrayIcon()
    {
        try
        {
            using var stream = typeof(TrayAppContext).Assembly
                .GetManifestResourceStream("KyuubiMask.Windows.kyuubimask.ico");
            if (stream != null)
                return new Icon(stream, SystemInformation.SmallIconSize);
        }
        catch
        {
            // A missing icon must never stop the mask from running.
        }
        return SystemIcons.Application;
    }

    private void ApplyMaskState()
    {
        if (_settings.MaskEnabled)
        {
            _banners.ApplyAll();
            _watcher.Start();
        }
        else
        {
            _watcher.Stop();
            _banners.RestoreAll();
            _overlay.Hide();
        }
        _maskToggle.Checked = _settings.MaskEnabled;
        _trayIcon.Text = _settings.MaskEnabled ? L.TrayMasking : L.TrayOff;
    }

    private void OnToggleMask(object? sender, EventArgs e)
    {
        _settings.MaskEnabled = !_settings.MaskEnabled;
        SettingsStore.Save(_settings);
        ApplyMaskState();
    }

    private async Task RefreshStartupToggleAsync()
    {
        var state = await StartupTaskController.GetStateAsync();
        if (state == null)
        {
            _startupToggle.Enabled = false;
            _startupToggle.Checked = false;
            return;
        }
        _startupToggle.Enabled = true;
        _startupToggle.Checked = StartupTaskController.IsEnabled(state);
    }

    private async void OnToggleStartup(object? sender, EventArgs e)
    {
        var wantEnabled = !_startupToggle.Checked;
        var state = await StartupTaskController.SetEnabledAsync(wantEnabled);
        if (state == null)
        {
            _startupToggle.Enabled = false;
            _startupToggle.Checked = false;
            MessageBox.Show(L.StartupUnavailable, "KyuubiMask",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        _startupToggle.Checked = StartupTaskController.IsEnabled(state);
        if (wantEnabled && state == StartupTaskState.DisabledByUser)
        {
            // Turned off in Windows Settings; only the user can undo that there.
            MessageBox.Show(L.StartupDisabledByUser, "KyuubiMask",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// One-time guide explaining why notification access is needed,
    /// with a button to grant it. Skipped (and marked shown) when
    /// access is already granted, e.g. for existing users upgrading.
    /// </summary>
    private async Task ShowFirstRunGuideIfNeededAsync()
    {
        if (_settings.FirstRunGuideShown) return;

        if (_watcher.AccessStatus == UserNotificationListenerAccessStatus.Allowed)
        {
            _settings.FirstRunGuideShown = true;
            SettingsStore.Save(_settings);
            return;
        }

        var answer = ShowFirstRunGuideDialog();

        _settings.FirstRunGuideShown = true;
        SettingsStore.Save(_settings);

        if (answer == DialogResult.Yes)
            await RequestAccessAndReportAsync();
    }

    /// <summary>
    /// Shows the welcome guide again on request (tray menu), e.g. for
    /// users who dismissed it or revoked access. Does not touch the
    /// first-run flag.
    /// </summary>
    private async void OnShowFirstRunGuide(object? sender, EventArgs e)
    {
        if (ShowFirstRunGuideDialog() == DialogResult.Yes)
            await RequestAccessAndReportAsync();
    }

    private static DialogResult ShowFirstRunGuideDialog()
        => MessageBox.Show(
            L.FirstRunBody, L.FirstRunTitle,
            MessageBoxButtons.YesNo, MessageBoxIcon.Information);

    private async void OnRequestAccess(object? sender, EventArgs e)
        => await RequestAccessAndReportAsync();

    private async Task RequestAccessAndReportAsync()
    {
        var status = await _watcher.RequestAccessAsync();
        var message = status switch
        {
            UserNotificationListenerAccessStatus.Allowed => L.AccessGranted,
            UserNotificationListenerAccessStatus.Denied => L.AccessDenied,
            _ => L.AccessUnspecified,
        };
        MessageBox.Show(message, "KyuubiMask", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OnOpenPrivacySettings(object? sender, EventArgs e)
    {
        Process.Start(new ProcessStartInfo("ms-settings:privacy-notifications")
        {
            UseShellExecute = true,
        });
    }

    private void OnOpenSettings(object? sender, EventArgs e)
    {
        using var form = new SettingsForm(_settings);
        if (form.ShowDialog() == DialogResult.OK)
        {
            SettingsStore.Save(_settings);
            ApplyMaskState();
        }
    }

    private void OnNotificationArrived(IncomingNotification incoming)
    {
        // Watcher events arrive off the UI thread.
        _uiContext.Post(_ =>
        {
            if (!_settings.MaskEnabled) return;
            // First-seen app: suppress its banner from now on.
            _banners.ApplyTo(incoming.AppUserModelId);
            if (MaskDecision.ShouldMask(_settings, incoming))
            {
                _overlay.ShowMask(
                    MaskDecision.OverlayLines(_settings, incoming),
                    _settings.OverlaySeconds);
            }
        }, null);
    }

    private void OnExit(object? sender, EventArgs e)
    {
        _watcher.Stop();
        _banners.RestoreAll();
        _trayIcon.Visible = false;
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _watcher.Dispose();
            _overlay.Dispose();
            _trayIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}
