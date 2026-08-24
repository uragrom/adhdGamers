using System.Windows;
using System.Windows.Interop;
using FocusScroll.Native;

namespace FocusScroll.Services;

public sealed class WindowStyleService
{
    public void Apply(Window window, bool clickThrough, bool hideFromAltTab, bool topMost)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero) return;
        var style = Win32.GetWindowLongPtr(handle, Win32.GWL_EXSTYLE).ToInt64();
        style = clickThrough ? style | Win32.WS_EX_TRANSPARENT | Win32.WS_EX_NOACTIVATE : style & ~(Win32.WS_EX_TRANSPARENT | Win32.WS_EX_NOACTIVATE);
        if (hideFromAltTab) style = (style | Win32.WS_EX_TOOLWINDOW) & ~Win32.WS_EX_APPWINDOW;
        else style = (style & ~Win32.WS_EX_TOOLWINDOW) | Win32.WS_EX_APPWINDOW;
        Win32.SetWindowLongPtr(handle, Win32.GWL_EXSTYLE, new IntPtr(style));
        Win32.SetWindowPos(handle, topMost ? Win32.HWND_TOPMOST : Win32.HWND_NOTOPMOST, 0, 0, 0, 0,
            Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE | Win32.SWP_FRAMECHANGED);
        var corner = Win32.DWMWCP_ROUND;
        _ = Win32.DwmSetWindowAttribute(handle, Win32.DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));
    }
}
