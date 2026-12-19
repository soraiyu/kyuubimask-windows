using System.Runtime.InteropServices;

namespace KyuubiMask.Windows;

/// <summary>
/// Small bottom-right overlay shown instead of the toast banner.
/// The window is excluded from screen capture
/// (WDA_EXCLUDEFROMCAPTURE, Windows 10 2004+), so people watching a
/// shared screen do not see it; only the person at the PC does.
/// Click-through and never takes focus.
/// </summary>
internal sealed class MaskOverlay : Form
{
    private const uint WdaExcludeFromCapture = 0x11;
    private const int WsExTransparent = 0x20;
    private const int WsExToolWindow = 0x80;
    private const int WsExNoActivate = 0x08000000;

    [DllImport("user32.dll")]
    private static extern bool SetWindowDisplayAffinity(IntPtr hwnd, uint affinity);

    private readonly Label _label;
    private readonly System.Windows.Forms.Timer _hideTimer;

    public MaskOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(32, 32, 36);
        Size = new Size(320, 84);

        _label = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14f),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 12, 0),
        };
        Controls.Add(_label);

        _hideTimer = new System.Windows.Forms.Timer();
        _hideTimer.Tick += (_, _) => { _hideTimer.Stop(); Hide(); };
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= WsExTransparent | WsExToolWindow | WsExNoActivate;
            return cp;
        }
    }

    protected override bool ShowWithoutActivation => true;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        SetWindowDisplayAffinity(Handle, WdaExcludeFromCapture);
    }

    public void ShowMask(IReadOnlyList<string> lines, int seconds)
    {
        _label.Text = string.Join(Environment.NewLine, lines);
        var area = Screen.PrimaryScreen?.WorkingArea ?? Screen.GetWorkingArea(this);
        Location = new Point(area.Right - Width - 16, area.Bottom - Height - 16);
        if (!Visible) Show();
        _hideTimer.Stop();
        _hideTimer.Interval = Math.Max(1, seconds) * 1000;
        _hideTimer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _hideTimer.Dispose();
        base.Dispose(disposing);
    }
}
