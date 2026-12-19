using System.Diagnostics;
using KyuubiMask.Core;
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
    private readonly SynchronizationContext _uiContext;

    public TrayAppContext()
    {
        _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();
        _settings = SettingsStore.Load();

        // Crash recovery first: undo any banner changes a previous
        // session left behind before deciding what to apply now.
        _banners.RecoverStaleBackup();

        _maskToggle = new ToolStripMenuItem("Mask mode", null, OnToggleMask)
        {
            Checked = _settings.MaskEnabled,
            CheckOnClick = false,
        };
        var menu = new ContextMenuStrip();
        menu.Items.Add(_maskToggle);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Request notification access", null, OnRequestAccess);
        menu.Items.Add("Open privacy settings", null, OnOpenPrivacySettings);
        menu.Items.Add("Settings…", null, OnOpenSettings);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, OnExit);

        _trayIcon = new NotifyIcon
        {
            Icon = LoadTrayIcon(),
            Text = "KyuubiMask",
            ContextMenuStrip = menu,
            Visible = true,
        };

        _watcher.NotificationArrived += OnNotificationArrived;
        ApplyMaskState();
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
        _trayIcon.Text = _settings.MaskEnabled ? "KyuubiMask (masking)" : "KyuubiMask (off)";
    }

    private void OnToggleMask(object? sender, EventArgs e)
    {
        _settings.MaskEnabled = !_settings.MaskEnabled;
        SettingsStore.Save(_settings);
        ApplyMaskState();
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

    private async void OnRequestAccess(object? sender, EventArgs e)
    {
        var status = await _watcher.RequestAccessAsync();
        var message = status switch
        {
            UserNotificationListenerAccessStatus.Allowed =>
                "Notification access granted.",
            UserNotificationListenerAccessStatus.Denied =>
                "Notification access denied. Open privacy settings to allow it.",
            _ => "Notification access not specified yet.",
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
