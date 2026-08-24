using System.Threading;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using FocusScroll.Models;
using FocusScroll.Services;
using FocusScroll.Views;
using FocusScroll.Localization;

namespace FocusScroll;

public partial class App : System.Windows.Application
{
    private Mutex? _singleInstance;
    private SettingsService? _settings;
    private OverlayWindow? _overlay;
    private SettingsWindow? _settingsWindow;
    private GlobalHotkeyService? _hotkeys;
    private TrayService? _tray;
    private StartupService? _startup;
    private bool _exiting;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var smokeTest = e.Args.Any(a => a.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase));
        var instanceName = smokeTest ? @"Local\FocusScroll.SmokeInstance" : @"Local\FocusScroll.SingleInstance";
        _singleInstance = new Mutex(true, instanceName, out var isFirst);
        if (!isFirst)
        {
            System.Windows.MessageBox.Show(Strings.AlreadyRunning, Strings.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown();
            return;
        }

        var smokeDirectory = smokeTest ? Path.Combine(Path.GetTempPath(), "FocusScrollSmoke") : null;
        _settings = new SettingsService(smokeDirectory);
        _settings.Load();
        if (smokeTest)
        {
            _settings.Current.OnboardingCompleted = true;
            _settings.Current.Behavior.StartMinimized = false;
        }
        _startup = new StartupService();
        _overlay = new OverlayWindow(_settings, new WindowFocusService(), new MonitorService(), new WindowStyleService());
        _overlay.SettingsRequested += (_, _) => ShowSettings();
        var handle = new WindowInteropHelper(_overlay).EnsureHandle();
        _hotkeys = new GlobalHotkeyService(handle);
        _hotkeys.HotkeyPressed += OnHotkeyPressed;
        var failures = _hotkeys.RegisterAll(_settings.Current.Hotkeys);

        _tray = new TrayService();
        _tray.ShowRequested += (_, _) => _overlay.ShowOverlay(true);
        _tray.HideRequested += (_, _) => _overlay.HideOverlay(true);
        _tray.ToggleInteractionRequested += (_, _) => _overlay.ToggleInteraction();
        _tray.MuteRequested += (_, _) => _ = _overlay.WebController.ToggleMuteAsync();
        _tray.SettingsRequested += (_, _) => ShowSettings();
        _tray.RestartWebViewRequested += (_, _) => _overlay.WebController.Reload();
        _tray.ExitRequested += (_, _) => ExitApplication();

        if (failures.Count > 0) _tray.ShowBalloon(Strings.HotkeyConflictTitle, string.Join(Environment.NewLine, failures));

        var minimizedArgument = e.Args.Any(a => a.Equals("--minimized", StringComparison.OrdinalIgnoreCase));
        if (!_settings.Current.OnboardingCompleted)
        {
            var onboarding = new FirstRunWindow(_settings, () => _overlay.ShowOverlay(true));
            onboarding.Show();
        }
        else if (!minimizedArgument && !_settings.Current.Behavior.StartMinimized)
        {
            _overlay.ShowOverlay(true);
        }

        if (smokeTest)
        {
            ShowSettings();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
            timer.Tick += (_, _) => { timer.Stop(); ExitApplication(); };
            timer.Start();
        }
    }

    private void OnHotkeyPressed(object? sender, HotkeyAction action)
    {
        if (_overlay is null) return;
        switch (action)
        {
            case HotkeyAction.ToggleOverlay: _overlay.ToggleOverlay(); break;
            case HotkeyAction.Next: if (_overlay.IsOverlayVisible) _ = _overlay.WebController.NextAsync(); break;
            case HotkeyAction.Previous: if (_overlay.IsOverlayVisible) _ = _overlay.WebController.PreviousAsync(); break;
            case HotkeyAction.Pause: if (_overlay.IsOverlayVisible) _ = _overlay.WebController.TogglePauseAsync(); break;
            case HotkeyAction.Mute: if (_overlay.IsOverlayVisible) _ = _overlay.WebController.ToggleMuteAsync(); break;
            case HotkeyAction.ToggleInteraction: _overlay.ToggleInteraction(); break;
            case HotkeyAction.FocusOverlay: _overlay.EnterInteractiveMode(); break;
            case HotkeyAction.Reload: if (_overlay.IsOverlayVisible) _overlay.WebController.Reload(); break;
        }
    }

    private IReadOnlyList<string> RegisterHotkeys() => _hotkeys?.RegisterAll(_settings!.Current.Hotkeys) ?? Array.Empty<string>();

    private void ShowSettings()
    {
        if (_settings is null || _startup is null || _overlay is null) return;
        if (_settingsWindow is { IsVisible: true }) { _settingsWindow.Activate(); return; }
        _settingsWindow = new SettingsWindow(
            _settings,
            _startup,
            RegisterHotkeys,
            () =>
            {
                _overlay.ApplyWindowSettings();
                _overlay.Reposition();
                _ = _overlay.WebController.ApplyAudioStateAsync();
            },
            provider =>
            {
                _overlay.WebController.SelectProvider(provider);
                _overlay.ShowOverlay(true);
            });
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
        _settingsWindow.Activate();
    }

    private void ExitApplication()
    {
        if (_exiting) return;
        _exiting = true;
        _settings?.Save();
        _hotkeys?.Dispose();
        _tray?.Dispose();
        _settingsWindow?.Close();
        _overlay?.CloseForExit();
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (!_exiting)
        {
            _hotkeys?.Dispose();
            _tray?.Dispose();
        }
        _singleInstance?.Dispose();
        base.OnExit(e);
    }
}
