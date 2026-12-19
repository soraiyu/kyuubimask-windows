using KyuubiMask.Core;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

namespace KyuubiMask.Windows;

/// <summary>
/// Watches incoming toasts via UserNotificationListener.
///
/// Requires package identity (MSIX) for NotificationChanged to fire;
/// without identity the subscription fails. Also requires the user's
/// consent (Settings → Privacy &amp; security → Notifications).
/// Notification title/body are deliberately never read: masking only
/// needs to know that something arrived, and from which app.
/// </summary>
internal sealed class NotificationWatcher : IDisposable
{
    private readonly UserNotificationListener _listener = UserNotificationListener.Current;
    private bool _subscribed;

    public event Action<IncomingNotification>? NotificationArrived;

    public UserNotificationListenerAccessStatus AccessStatus => _listener.GetAccessStatus();

    /// <summary>Runs the Windows consent prompt. Call from the UI thread.</summary>
    public async Task<UserNotificationListenerAccessStatus> RequestAccessAsync()
        => await _listener.RequestAccessAsync();

    public void Start()
    {
        if (_subscribed) return;
        _listener.NotificationChanged += OnNotificationChanged;
        _subscribed = true;
    }

    public void Stop()
    {
        if (!_subscribed) return;
        _listener.NotificationChanged -= OnNotificationChanged;
        _subscribed = false;
    }

    private async void OnNotificationChanged(
        UserNotificationListener sender,
        UserNotificationChangedEventArgs args)
    {
        if (args.ChangeKind != UserNotificationChangedKind.Added) return;
        try
        {
            var notifications = await sender.GetNotificationsAsync(NotificationKinds.Toast);
            var match = notifications.FirstOrDefault(n => n.Id == args.UserNotificationId);
            if (match == null) return;

            var appInfo = match.AppInfo;
            var incoming = new IncomingNotification(
                AppUserModelId: appInfo?.AppUserModelId ?? string.Empty,
                AppName: appInfo?.DisplayInfo?.DisplayName ?? string.Empty);
            NotificationArrived?.Invoke(incoming);
        }
        catch
        {
            // A missed mask notice is acceptable; a crash is not.
            // The banner is already suppressed, so nothing leaks.
        }
    }

    public void Dispose() => Stop();
}
