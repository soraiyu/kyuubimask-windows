# KyuubiMask for Windows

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

**Requires Windows 11.** (Windows 10 is not supported: the package
uses flexible virtualization with key-scoped exclusions, which
needs Windows 11 / build 20348 or later.)

> **Status: verified on a real Windows 11 machine (2026-12-20),
> Microsoft Store release in preparation.** Consent, detection,
> mask display, banner suppression, restore on toggle-off and on
> exit, Japanese UI, autostart, and capture exclusion in a Google
> Meet screen share are confirmed. One caveat: if you uninstall
> while mask mode is on, banners do not come back immediately —
> they are restored at your next sign-in (see below). Note: from
> v0.1.4-test the package switched from disabling virtualization
> wholesale to excluding only the two registry keys and the app's
> own AppData folder; re-verification of that shape on a real
> machine is pending.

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
   already off are never touched. If the app is uninstalled while
   mask mode is on, there is no exit-time restore, so banners stay
   suppressed (notifications still arrive in Notification Center)
   until the `RunOnce` insurance restores them at your next
   sign-in. This was confirmed on a real machine on 2026-12-20.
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
- **Show the welcome guide again** — reopens the first-launch guide.

The UI follows the Windows display language: Japanese, Simplified
Chinese, Traditional Chinese, or Korean, with English for everything
else. The default mask text follows the same language on a fresh
install. The Chinese and Korean texts are AI-generated and not
native-speaker verified.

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

## Verification status (real Windows 11, 2026-12-20)

Confirmed: identity-packaged install, consent flow, detection of
other apps' toasts, mask overlay, banner suppression, restore on
toggle-off / re-on / exit, capture exclusion in Google Meet
full-screen sharing, Japanese tray UI, autostart via StartupTask,
and uninstall restore taking effect at the next sign-in.

Still unverified:

- First-run guide from a not-yet-consented state
- Capture exclusion in Zoom / Teams / OBS
- Whether `AppListEntry="none"` in the sparse manifest hides the app
  from the privacy consent list (sparse distribution only)

## License

MIT
