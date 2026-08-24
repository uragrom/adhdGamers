using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using FocusScroll.Models;

namespace FocusScroll.Services;

public sealed class MonitorService
{
    public Rect GetWorkArea(Window window, AppSettings settings, IntPtr previousWindow)
    {
        Screen screen;
        var screens = Screen.AllScreens;
        if (settings.Monitor.Mode.Equals("Preferred", StringComparison.OrdinalIgnoreCase) && screens.Length > 0)
            screen = screens[Math.Clamp(settings.Monitor.PreferredMonitor, 0, screens.Length - 1)];
        else if (settings.Monitor.Mode.Equals("Primary", StringComparison.OrdinalIgnoreCase))
            screen = Screen.PrimaryScreen ?? screens[0];
        else if (previousWindow != IntPtr.Zero)
            screen = Screen.FromHandle(previousWindow);
        else
            screen = Screen.FromHandle(new System.Windows.Interop.WindowInteropHelper(window).Handle);

        var dpi = VisualTreeHelper.GetDpi(window);
        var area = screen.WorkingArea;
        return new Rect(area.Left / dpi.DpiScaleX, area.Top / dpi.DpiScaleY,
            area.Width / dpi.DpiScaleX, area.Height / dpi.DpiScaleY);
    }
}
