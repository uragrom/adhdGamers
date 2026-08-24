using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using FocusScroll.Services;
using FocusScroll.ViewModels;
using FocusScroll.Web;
using FocusScroll.Localization;
using Microsoft.Web.WebView2.Core;

namespace FocusScroll.Views;

public partial class OverlayWindow : Window
{
    private readonly SettingsService _settings;
    private readonly WindowFocusService _focus;
    private readonly MonitorService _monitors;
    private readonly WindowStyleService _styles;
    private readonly OverlayViewModel _viewModel = new();
    private bool _allowClose;
    private bool _initialized;
    private bool _suppressPlacementSave;

    public WebContentController WebController { get; }
    public bool IsOverlayVisible => IsVisible && Visibility == Visibility.Visible;
    public IntPtr Handle => new WindowInteropHelper(this).Handle;
    public event EventHandler? SettingsRequested;

    public OverlayWindow(SettingsService settings, WindowFocusService focus, MonitorService monitors, WindowStyleService styles)
    {
        InitializeComponent();
        _settings = settings;
        _focus = focus;
        _monitors = monitors;
        _styles = styles;
        DataContext = _viewModel;
        WebController = new WebContentController(Browser, settings);
        WebController.StatusChanged += (_, status) => Dispatcher.Invoke(() => _viewModel.Status = status);
        SourceInitialized += (_, _) => ApplyWindowSettings();
        SizeChanged += (_, _) => SavePlacement();
        LocationChanged += (_, _) => SavePlacement();
    }

    public async Task InitializeWebViewAsync()
    {
        if (_initialized) return;
        try
        {
            await WebController.InitializeAsync();
            _initialized = true;
        }
        catch (WebView2RuntimeNotFoundException)
        {
            WebViewError.Visibility = Visibility.Visible;
            _viewModel.Status = Strings.WebViewMissing;
        }
        catch (Exception ex)
        {
            WebViewError.Visibility = Visibility.Visible;
            _viewModel.Status = Strings.IsRussian ? $"Ошибка WebView: {ex.Message}" : $"WebView failed: {ex.Message}";
        }
    }

    public async void ShowOverlay(bool takeFocus = true)
    {
        if (IsOverlayVisible)
        {
            if (takeFocus && !IsInputPassthrough) Activate();
            return;
        }

        _focus.Capture(Handle);
        ApplyWindowSettings();
        PositionWindow(animate: _settings.Current.Animation.Enabled);
        ShowActivated = takeFocus && !IsInputPassthrough;
        Show();
        if (!_initialized) await InitializeWebViewAsync();
        if (_settings.Current.Behavior.UnmuteWhenShown)
        {
            _settings.Current.Audio.Muted = false;
            _settings.Save();
        }
        _ = WebController.SetMutedAsync(_settings.Current.Audio.Muted);
        _ = WebController.SetVolumeAsync(_settings.Current.Audio.Volume);
        if (takeFocus && !IsInputPassthrough) Activate();
    }

    public void HideOverlay(bool restoreFocus)
    {
        if (!IsOverlayVisible) return;
        _settings.Current.Overlay.LastLeft = Left;
        _settings.Current.Overlay.LastTop = Top;
        _settings.Save();
        Hide();
        if (_settings.Current.Behavior.PauseWhenHidden) _ = WebController.PauseAsync();
        if (_settings.Current.Behavior.MuteWhenHidden) _ = WebController.SetMutedAsync(true);
        if (restoreFocus && _settings.Current.Behavior.RestorePreviousWindow) _focus.Restore();
    }

    public void ToggleOverlay()
    {
        if (IsOverlayVisible) HideOverlay(true); else ShowOverlay(true);
    }

    public void ToggleInteraction()
    {
        var behavior = _settings.Current.Behavior;
        behavior.BackgroundControlOnly = !behavior.BackgroundControlOnly;
        _settings.Current.Overlay.ClickThrough = behavior.BackgroundControlOnly;
        _settings.Save();
        ApplyWindowSettings();
        if (!behavior.BackgroundControlOnly && IsOverlayVisible) Activate();
        else if (behavior.BackgroundControlOnly && IsOverlayVisible && behavior.RestorePreviousWindow) _focus.Restore();
    }

    public void EnterInteractiveMode()
    {
        _settings.Current.Behavior.BackgroundControlOnly = false;
        _settings.Current.Overlay.ClickThrough = false;
        _settings.Save();
        ApplyWindowSettings();
        ShowOverlay(true);
        Activate();
    }

    public void ApplyWindowSettings()
    {
        var options = _settings.Current.Overlay;
        Width = options.Width;
        Height = options.Height;
        Opacity = options.Opacity;
        Topmost = options.AlwaysOnTop;
        ShowInTaskbar = !_settings.Current.Behavior.HideFromTaskbar;
        ModeIndicator.Visibility = options.ShowModeIndicator ? Visibility.Visible : Visibility.Collapsed;
        _viewModel.Mode = _settings.Current.Behavior.BackgroundControlOnly ? Strings.ModeHotkeys : options.ClickThrough ? Strings.ModePass : Strings.ModeInteractive;
        _styles.Apply(this, IsInputPassthrough, _settings.Current.Behavior.HideFromAltTab, options.AlwaysOnTop);
    }

    public void Reposition() => PositionWindow(false);
    private bool IsInputPassthrough => _settings.Current.Behavior.BackgroundControlOnly || _settings.Current.Overlay.ClickThrough;

    private void PositionWindow(bool animate)
    {
        _suppressPlacementSave = true;
        var options = _settings.Current.Overlay;
        var area = _monitors.GetWorkArea(this, _settings.Current, _focus.PreviousWindow);
        var width = Math.Min(options.Width, area.Width);
        var height = Math.Min(options.Height, area.Height);
        Width = Math.Max(MinWidth, width);
        Height = Math.Max(MinHeight, height);
        var targetTop = options.CenterVertically ? area.Top + (area.Height - Height) / 2 + options.OffsetY : area.Top + options.OffsetY;
        var targetLeft = options.Side.Equals("Left", StringComparison.OrdinalIgnoreCase)
            ? area.Left + options.OffsetX
            : area.Right - Width - options.OffsetX;
        if (options.RememberPosition && options.LastLeft != 0)
        {
            targetLeft = Math.Clamp(options.LastLeft, area.Left, Math.Max(area.Left, area.Right - Width));
            targetTop = Math.Clamp(options.LastTop, area.Top, Math.Max(area.Top, area.Bottom - Height));
        }
        Top = Math.Clamp(targetTop, area.Top, Math.Max(area.Top, area.Bottom - Height));

        if (animate && _settings.Current.Animation.DurationMs > 0)
        {
            Left = options.Side.Equals("Left", StringComparison.OrdinalIgnoreCase) ? area.Left - Width - 12 : area.Right + 12;
            var animation = new DoubleAnimation(targetLeft, TimeSpan.FromMilliseconds(_settings.Current.Animation.DurationMs))
            {
                EasingFunction = new QuarticEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };
            animation.Completed += (_, _) => { Left = targetLeft; _suppressPlacementSave = false; };
            BeginAnimation(LeftProperty, animation);
        }
        else
        {
            Left = targetLeft;
            _suppressPlacementSave = false;
        }
    }

    private void SavePlacement()
    {
        if (_suppressPlacementSave || !IsLoaded) return;
        _settings.Current.Overlay.Width = ActualWidth;
        _settings.Current.Overlay.Height = ActualHeight;
        if (_settings.Current.Overlay.RememberPosition)
        {
            _settings.Current.Overlay.LastLeft = Left;
            _settings.Current.Overlay.LastTop = Top;
        }
        _settings.Save();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_allowClose && _settings.Current.Behavior.MinimizeToTray)
        {
            e.Cancel = true;
            HideOverlay(true);
            return;
        }
        base.OnClosing(e);
    }

    public void CloseForExit() { _allowClose = true; Close(); }
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.ClickCount == 1 && !IsInputPassthrough) DragMove(); }
    private void Back_Click(object sender, RoutedEventArgs e) => WebController.Back();
    private void Forward_Click(object sender, RoutedEventArgs e) => WebController.Forward();
    private void Home_Click(object sender, RoutedEventArgs e) => WebController.NavigateHome();
    private void Reload_Click(object sender, RoutedEventArgs e) => WebController.Reload();
    private void Mute_Click(object sender, RoutedEventArgs e) => _ = WebController.ToggleMuteAsync();
    private void Settings_Click(object sender, RoutedEventArgs e) => SettingsRequested?.Invoke(this, EventArgs.Empty);
    private void Hide_Click(object sender, RoutedEventArgs e) => HideOverlay(true);
    private void RuntimeDownload_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://developer.microsoft.com/microsoft-edge/webview2/") { UseShellExecute = true });
    }
}
