using KyuubiMask.Core;

namespace KyuubiMask.Windows;

/// <summary>Minimal settings editor; items mirror the Linux config.</summary>
internal sealed class SettingsForm : Form
{
    private readonly Settings _settings;
    private readonly TextBox _maskText = new() { Width = 220 };
    private readonly CheckBox _showAppName = new() { Text = "Show app name", AutoSize = true };
    private readonly CheckBox _maskCritical = new() { Text = "Mask critical notifications too", AutoSize = true };
    private readonly NumericUpDown _overlaySeconds = new() { Minimum = 1, Maximum = 60, Width = 70 };

    public SettingsForm(Settings settings)
    {
        _settings = settings;
        Text = "KyuubiMask settings";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(360, 230);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12),
            AutoSize = true,
        };
        layout.Controls.Add(new Label { Text = "Mask text", AutoSize = true }, 0, 0);
        layout.Controls.Add(_maskText, 1, 0);
        layout.Controls.Add(_showAppName, 1, 1);
        layout.Controls.Add(_maskCritical, 1, 2);
        layout.Controls.Add(new Label { Text = "Overlay seconds", AutoSize = true }, 0, 3);
        layout.Controls.Add(_overlaySeconds, 1, 3);

        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 40,
            Padding = new Padding(8),
        };
        buttons.Controls.Add(ok);
        buttons.Controls.Add(cancel);
        ok.Click += OnOk;

        Controls.Add(layout);
        Controls.Add(buttons);
        AcceptButton = ok;
        CancelButton = cancel;

        _maskText.Text = _settings.MaskText;
        _showAppName.Checked = _settings.ShowAppName;
        _maskCritical.Checked = _settings.MaskCritical;
        _overlaySeconds.Value = Math.Clamp(_settings.OverlaySeconds, 1, 60);
    }

    private void OnOk(object? sender, EventArgs e)
    {
        _settings.MaskText = _maskText.Text;
        _settings.ShowAppName = _showAppName.Checked;
        _settings.MaskCritical = _maskCritical.Checked;
        _settings.OverlaySeconds = (int)_overlaySeconds.Value;
        _settings.Normalized();
    }
}
