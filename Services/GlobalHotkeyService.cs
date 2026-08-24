using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Interop;
using FocusScroll.Models;
using FocusScroll.Native;
using FocusScroll.Localization;

namespace FocusScroll.Services;

public sealed class GlobalHotkeyService : IDisposable
{
    private readonly HwndSource _source;
    private readonly Dictionary<int, HotkeyAction> _actions = new();
    private int _nextId = 0x5100;

    public event EventHandler<HotkeyAction>? HotkeyPressed;

    public GlobalHotkeyService(IntPtr windowHandle)
    {
        _source = HwndSource.FromHwnd(windowHandle) ?? throw new InvalidOperationException("Window handle is not ready.");
        _source.AddHook(WndProc);
    }

    public IReadOnlyList<string> RegisterAll(HotkeyOptions settings)
    {
        UnregisterAll();
        var failures = new List<string>();
        Register(HotkeyAction.ToggleOverlay, settings.ToggleOverlay, failures);
        Register(HotkeyAction.Next, settings.Next, failures);
        Register(HotkeyAction.Previous, settings.Previous, failures);
        Register(HotkeyAction.Pause, settings.Pause, failures);
        Register(HotkeyAction.Mute, settings.Mute, failures);
        Register(HotkeyAction.ToggleInteraction, settings.ToggleInteraction, failures);
        Register(HotkeyAction.FocusOverlay, settings.FocusOverlay, failures);
        Register(HotkeyAction.Reload, settings.Reload, failures);
        return failures;
    }

    private void Register(HotkeyAction action, string text, List<string> failures)
    {
        if (!HotkeyBinding.TryParse(text, out var binding))
        {
            failures.Add($"{Strings.ActionName(action)}: {Strings.InvalidBinding} '{text}'");
            return;
        }

        uint modifiers = Win32.MOD_NOREPEAT;
        if (binding.Ctrl) modifiers |= Win32.MOD_CONTROL;
        if (binding.Shift) modifiers |= Win32.MOD_SHIFT;
        if (binding.Alt) modifiers |= Win32.MOD_ALT;
        if (binding.Win) modifiers |= Win32.MOD_WIN;
        var virtualKey = (uint)KeyInterop.VirtualKeyFromKey(binding.Key);
        var id = _nextId++;
        if (!Win32.RegisterHotKey(_source.Handle, id, modifiers, virtualKey))
        {
            var reason = new Win32Exception().Message;
            failures.Add($"{Strings.ActionName(action)}: {text} ({reason})");
            return;
        }
        _actions[id] = action;
    }

    public void UnregisterAll()
    {
        foreach (var id in _actions.Keys) Win32.UnregisterHotKey(_source.Handle, id);
        _actions.Clear();
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == Win32.WM_HOTKEY && _actions.TryGetValue(wParam.ToInt32(), out var action))
        {
            handled = true;
            HotkeyPressed?.Invoke(this, action);
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        UnregisterAll();
        _source.RemoveHook(WndProc);
        GC.SuppressFinalize(this);
    }
}
