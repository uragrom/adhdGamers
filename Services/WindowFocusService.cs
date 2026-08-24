using System.Diagnostics;
using FocusScroll.Native;

namespace FocusScroll.Services;

public sealed class WindowFocusService
{
    public IntPtr PreviousWindow { get; private set; }
    public string? PreviousProcessName { get; private set; }

    public void Capture(IntPtr ownWindow)
    {
        var foreground = Win32.GetForegroundWindow();
        if (foreground == IntPtr.Zero || foreground == ownWindow) return;
        PreviousWindow = foreground;
        try
        {
            NativeMethods.GetWindowThreadProcessId(foreground, out var processId);
            PreviousProcessName = Process.GetProcessById((int)processId).ProcessName;
        }
        catch { PreviousProcessName = null; }
    }

    public bool Restore()
    {
        var target = PreviousWindow;
        PreviousWindow = IntPtr.Zero;
        if (target == IntPtr.Zero || !Win32.IsWindow(target)) return false;
        if (Win32.IsIconic(target)) Win32.ShowWindow(target, Win32.SW_RESTORE);
        return Win32.SetForegroundWindow(target);
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    }
}
