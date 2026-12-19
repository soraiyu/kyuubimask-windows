using Windows.ApplicationModel;

namespace KyuubiMask.Windows;

/// <summary>
/// "Start with Windows" via the MSIX StartupTask extension declared
/// in the package manifest (TaskId must match). Without package
/// identity (plain exe run) the API throws; callers treat that as
/// "unavailable" and disable the menu item instead of crashing.
/// </summary>
internal static class StartupTaskController
{
    public const string TaskId = "KyuubiMaskStartup";

    /// <summary>Current state, or null when the API is unavailable.</summary>
    public static async Task<StartupTaskState?> GetStateAsync()
    {
        try
        {
            var task = await StartupTask.GetAsync(TaskId);
            return task.State;
        }
        catch
        {
            return null;
        }
    }

    public static bool IsEnabled(StartupTaskState? state) =>
        state is StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy;

    /// <summary>
    /// Enables or disables the task and returns the resulting state,
    /// or null when the API is unavailable. Note that when the user
    /// turned it off in Windows Settings (DisabledByUser), the API
    /// cannot turn it back on; the state stays DisabledByUser and
    /// the caller should point the user to Settings.
    /// </summary>
    public static async Task<StartupTaskState?> SetEnabledAsync(bool enable)
    {
        try
        {
            var task = await StartupTask.GetAsync(TaskId);
            if (enable)
                return await task.RequestEnableAsync();
            task.Disable();
            return task.State;
        }
        catch
        {
            return null;
        }
    }
}
