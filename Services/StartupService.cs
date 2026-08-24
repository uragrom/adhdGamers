using Microsoft.Win32;

namespace FocusScroll.Services;

public sealed class StartupService
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "FocusScroll";

    public void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
        if (key is null) return;
        if (enabled)
        {
            var path = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(path)) key.SetValue(ValueName, $"\"{path}\" --minimized");
        }
        else key.DeleteValue(ValueName, false);
    }
}
