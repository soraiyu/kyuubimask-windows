# KyuubiMask for Windows (prototype skeleton)

[日本語版 README](README.ja.md)

Mask desktop notification content on Windows: you can tell something
arrived, but the sender, subject, and body do not show on screen.
The Windows sibling of
[KyuubiMask for Android](https://github.com/soraiyu/KyuubiMask) and
[KyuubiMask for Linux](https://github.com/soraiyu/kyuubimask-linux) —
same idea, adapted to how Windows notifications work.
Useful when screen-sharing, presenting, or just working where other
people can see your screen.

Fully offline. No network access, no accounts, no telemetry. MIT.

> **Status: skeleton, not yet verified on a real Windows machine.**
> The code compiles and the pure logic is unit-tested, but toast
> detection, the consent flow, and capture exclusion have not been
> confirmed on actual Windows yet. Do not rely on it for a real
> presentation until that verification is done.

## How it is supposed to work

Windows has no API to intercept a toast before it shows, so this
tool combines three pieces:

1. **Banner suppression** — while mask mode is on, the per-app
   "show notification banner" setting (`ShowBanner` in the registry)
   is switched off for known apps. Notifications still land in
   Notification Center and sounds still play; only the pop-up banner
   is gone. Original values are backed up first and restored when
   mask mode turns off or the app exits, with a `RunOnce` registry
   import as insurance against power loss. Apps whose banners were
   already off are never touched.
2. **Detection** — `UserNotificationListener` watches for incoming
   toasts. This needs package identity (MSIX) and your consent in
   Settings → Privacy & security → Notifications.
3. **Mask overlay** — when a notification arrives, a small overlay
   shows only `新しい通知` ("new notification"), optionally with the
   app name. The overlay window is excluded from screen capture
   (`WDA_EXCLUDEFROMCAPTURE`), so people watching your shared screen
   do not even see the mask notice. Only you do.

Known gaps, by design or by platform:

- The **first** notification from an app that has never notified
  before can still show its banner once, because there is no
  per-app setting to switch off until it has notified. The app
  suppresses it from the second notification on.
- Notification Center itself still holds the original text.
  Opening it while sharing will show everything.
- Apps that draw their own pop-ups instead of using Windows toasts
  are neither detected nor suppressed.

## Usage (once packaged)

The app lives in the system tray:

- **Mask mode** — toggle masking on/off. Starts on (fail-safe).
- **Start with Windows** — opt-in autostart (MSIX StartupTask).
- **Request notification access** — runs the Windows consent flow.
  A one-time guide explains this on first launch.
- **Open privacy settings** — if access was denied.
- **Settings…** — mask text, show app name, mask critical,
  overlay duration. Stored in `%APPDATA%\KyuubiMask\settings.json`.

The UI is Japanese when the Windows display language is Japanese,
and English otherwise.

## Building

Requires the .NET 8 SDK. The core logic and tests build anywhere;
the WinForms app targets Windows but can be compiled from Linux with
`EnableWindowsTargeting` (already set in the project).

```sh
dotnet test tests/KyuubiMask.Core.Tests
dotnet build src/KyuubiMask.Windows -c Release
dotnet publish src/KyuubiMask.Windows -c Release -r win-x64 --self-contained
```

Running it for real needs package identity: see `packaging/` for
MSIX manifest drafts (Microsoft Store full MSIX and sparse package
for GitHub distribution). Publisher values are placeholders.

CI (`.github/workflows/build.yml`) builds and tests on
`windows-latest` and uploads two artifacts: the published app
(`KyuubiMask-win-x64`) and a sideloadable test MSIX
(`KyuubiMask-msix-test`) signed with a throwaway self-signed
certificate generated inside CI (only the public `.cer` ships;
the private key never leaves the runner). To verify on a real
Windows machine, download the MSIX artifact and follow
[TESTING.ja.md](TESTING.ja.md) (Japanese).

## Verification still needed (real Windows)

- Identity-packaged install → consent prompt → `NotificationChanged`
  actually firing for other apps' toasts
- Whether `AppListEntry="none"` in the sparse manifest hides the app
  from the privacy consent list
- Capture exclusion in Zoom / Teams / Meet / OBS screen sharing
- Whether `ShowBanner` changes apply immediately or need sign-out
- Registry writes from a full-MSIX (runFullTrust) process

## License

MIT
