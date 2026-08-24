using System.Drawing;
using System.Windows.Forms;
using FocusScroll.Localization;

namespace FocusScroll.Services;

public sealed class TrayService : IDisposable
{
    private readonly NotifyIcon _icon;
    public event EventHandler? ShowRequested;
    public event EventHandler? HideRequested;
    public event EventHandler? ToggleInteractionRequested;
    public event EventHandler? MuteRequested;
    public event EventHandler? SettingsRequested;
    public event EventHandler? RestartWebViewRequested;
    public event EventHandler? ExitRequested;

    public TrayService()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add(Strings.TrayShow, null, (_, _) => ShowRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Strings.TrayHide, null, (_, _) => HideRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Strings.TrayInteraction, null, (_, _) => ToggleInteractionRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Strings.TrayMute, null, (_, _) => MuteRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Strings.Settings, null, (_, _) => SettingsRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(Strings.TrayRestart, null, (_, _) => RestartWebViewRequested?.Invoke(this, EventArgs.Empty));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Strings.TrayExit, null, (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty));
        _icon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "FocusScroll",
            Visible = true,
            ContextMenuStrip = menu
        };
        _icon.DoubleClick += (_, _) => ShowRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowBalloon(string title, string message)
    {
        _icon.BalloonTipTitle = title;
        _icon.BalloonTipText = message;
        _icon.ShowBalloonTip(3500);
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
        GC.SuppressFinalize(this);
    }
}
