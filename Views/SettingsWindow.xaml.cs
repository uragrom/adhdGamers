using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using FocusScroll.Models;
using FocusScroll.Services;
using FocusScroll.ViewModels;
using FocusScroll.Localization;

namespace FocusScroll.Views;

public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;
    private readonly StartupService _startup;
    private readonly Func<IReadOnlyList<string>> _registerHotkeys;
    private readonly Action _applyOverlay;
    private readonly Action<string> _openProvider;
    private bool _loading = true;

    public SettingsWindow(SettingsService settings, StartupService startup, Func<IReadOnlyList<string>> registerHotkeys, Action applyOverlay, Action<string> openProvider)
    {
        InitializeComponent();
        _viewModel = new SettingsViewModel(settings);
        _startup = startup;
        _registerHotkeys = registerHotkeys;
        _applyOverlay = applyOverlay;
        _openProvider = openProvider;
        LoadControls();
        _loading = false;
    }

    private void LoadControls()
    {
        var s = _viewModel.Settings;
        StartMinimizedBox.IsChecked = s.Behavior.StartMinimized;
        StartWithWindowsBox.IsChecked = s.Behavior.StartWithWindows;
        MinimizeToTrayBox.IsChecked = s.Behavior.MinimizeToTray;
        WidthBox.Text = s.Overlay.Width.ToString("0", CultureInfo.InvariantCulture);
        HeightBox.Text = s.Overlay.Height.ToString("0", CultureInfo.InvariantCulture);
        OpacitySlider.Value = s.Overlay.Opacity * 100;
        SelectCombo(SideBox, s.Overlay.Side);
        CenterVerticallyBox.IsChecked = s.Overlay.CenterVertically;
        RememberPositionBox.IsChecked = s.Overlay.RememberPosition;
        AnimationsBox.IsChecked = s.Animation.Enabled;
        AnimationDurationBox.Text = s.Animation.DurationMs.ToString(CultureInfo.InvariantCulture);
        ToggleHotkeyBox.Text = s.Hotkeys.ToggleOverlay;
        NextHotkeyBox.Text = s.Hotkeys.Next;
        PreviousHotkeyBox.Text = s.Hotkeys.Previous;
        PauseHotkeyBox.Text = s.Hotkeys.Pause;
        MuteHotkeyBox.Text = s.Hotkeys.Mute;
        InteractionHotkeyBox.Text = s.Hotkeys.ToggleInteraction;
        FocusHotkeyBox.Text = s.Hotkeys.FocusOverlay;
        ReloadHotkeyBox.Text = s.Hotkeys.Reload;
        BackgroundOnlyBox.IsChecked = s.Behavior.BackgroundControlOnly;
        AlwaysOnTopBox.IsChecked = s.Overlay.AlwaysOnTop;
        RestoreFocusBox.IsChecked = s.Behavior.RestorePreviousWindow;
        PauseHiddenBox.IsChecked = s.Behavior.PauseWhenHidden;
        MuteHiddenBox.IsChecked = s.Behavior.MuteWhenHidden;
        UnmuteShownBox.IsChecked = s.Behavior.UnmuteWhenShown;
        HideTaskbarBox.IsChecked = s.Behavior.HideFromTaskbar;
        HideAltTabBox.IsChecked = s.Behavior.HideFromAltTab;
        SelectCombo(MonitorModeBox, s.Monitor.Mode);
        SelectCombo(ProviderBox, s.Content.Provider);
        CustomUrlBox.Text = s.Content.CustomUrl;
        MutedBox.IsChecked = s.Audio.Muted;
        VolumeSlider.Value = s.Audio.Volume * 100;
        ClickThroughBox.IsChecked = s.Overlay.ClickThrough;
        ModeIndicatorBox.IsChecked = s.Overlay.ShowModeIndicator;
        OffsetXBox.Text = s.Overlay.OffsetX.ToString("0", CultureInfo.InvariantCulture);
        OffsetYBox.Text = s.Overlay.OffsetY.ToString("0", CultureInfo.InvariantCulture);
    }

    private static void SelectCombo(System.Windows.Controls.ComboBox combo, string value)
    {
        combo.SelectedItem = combo.Items.Cast<ComboBoxItem>().FirstOrDefault(i => string.Equals((i.Tag ?? i.Content)?.ToString(), value, StringComparison.OrdinalIgnoreCase)) ?? combo.Items[0];
    }

    private void SaveControls()
    {
        if (_loading) return;
        var s = _viewModel.Settings;
        s.Behavior.StartMinimized = StartMinimizedBox.IsChecked == true;
        s.Behavior.StartWithWindows = StartWithWindowsBox.IsChecked == true;
        s.Behavior.MinimizeToTray = MinimizeToTrayBox.IsChecked == true;
        if (double.TryParse(WidthBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var width)) s.Overlay.Width = Math.Clamp(width, 300, 1600);
        if (double.TryParse(HeightBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var height)) s.Overlay.Height = Math.Clamp(height, 500, 1600);
        s.Overlay.Opacity = OpacitySlider.Value / 100;
        s.Overlay.Side = Selected(SideBox);
        s.Overlay.CenterVertically = CenterVerticallyBox.IsChecked == true;
        s.Overlay.RememberPosition = RememberPositionBox.IsChecked == true;
        s.Animation.Enabled = AnimationsBox.IsChecked == true;
        if (int.TryParse(AnimationDurationBox.Text, out var duration)) s.Animation.DurationMs = Math.Clamp(duration, 0, 1000);
        s.Behavior.BackgroundControlOnly = BackgroundOnlyBox.IsChecked == true;
        s.Overlay.AlwaysOnTop = AlwaysOnTopBox.IsChecked == true;
        s.Behavior.RestorePreviousWindow = RestoreFocusBox.IsChecked == true;
        s.Behavior.PauseWhenHidden = PauseHiddenBox.IsChecked == true;
        s.Behavior.MuteWhenHidden = MuteHiddenBox.IsChecked == true;
        s.Behavior.UnmuteWhenShown = UnmuteShownBox.IsChecked == true;
        s.Behavior.HideFromTaskbar = HideTaskbarBox.IsChecked == true;
        s.Behavior.HideFromAltTab = HideAltTabBox.IsChecked == true;
        s.Monitor.Mode = Selected(MonitorModeBox);
        s.Audio.Muted = MutedBox.IsChecked == true;
        s.Audio.Volume = VolumeSlider.Value / 100;
        s.Overlay.ClickThrough = ClickThroughBox.IsChecked == true;
        s.Overlay.ShowModeIndicator = ModeIndicatorBox.IsChecked == true;
        if (double.TryParse(OffsetXBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var x)) s.Overlay.OffsetX = Math.Clamp(x, -500, 500);
        if (double.TryParse(OffsetYBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var y)) s.Overlay.OffsetY = Math.Clamp(y, -1000, 1000);
        _viewModel.Save();
        _startup.SetEnabled(s.Behavior.StartWithWindows);
        _applyOverlay();
        SaveStatus.Text = string.Format(Strings.SavedAt, DateTime.Now.ToString("t"));
    }

    private static string Selected(System.Windows.Controls.ComboBox combo)
    {
        var item = combo.SelectedItem as ComboBoxItem;
        return (item?.Tag ?? item?.Content)?.ToString() ?? string.Empty;
    }
    private void ControlChanged(object sender, RoutedEventArgs e) => SaveControls();
    private void ControlLostFocus(object sender, RoutedEventArgs e) => SaveControls();
    private void SelectionChanged(object sender, SelectionChangedEventArgs e) => SaveControls();
    private void SliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => SaveControls();

    private void ApplyHotkeys_Click(object sender, RoutedEventArgs e)
    {
        var boxes = new[] { ToggleHotkeyBox, NextHotkeyBox, PreviousHotkeyBox, PauseHotkeyBox, MuteHotkeyBox, InteractionHotkeyBox, FocusHotkeyBox, ReloadHotkeyBox };
        var invalid = boxes.Where(b => !HotkeyBinding.TryParse(b.Text, out _)).ToList();
        var duplicates = boxes.GroupBy(b => b.Text.Replace(" ", ""), StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).ToList();
        if (invalid.Count > 0 || duplicates.Count > 0)
        {
            HotkeyStatus.Text = invalid.Count > 0 ? Strings.InvalidHotkeys : Strings.DuplicateHotkeys;
            return;
        }
        var h = _viewModel.Settings.Hotkeys;
        h.ToggleOverlay = ToggleHotkeyBox.Text;
        h.Next = NextHotkeyBox.Text;
        h.Previous = PreviousHotkeyBox.Text;
        h.Pause = PauseHotkeyBox.Text;
        h.Mute = MuteHotkeyBox.Text;
        h.ToggleInteraction = InteractionHotkeyBox.Text;
        h.FocusOverlay = FocusHotkeyBox.Text;
        h.Reload = ReloadHotkeyBox.Text;
        _viewModel.Save();
        var failures = _registerHotkeys();
        HotkeyStatus.Text = failures.Count == 0 ? Strings.HotkeysRegistered : Strings.HotkeyConflicts + string.Join("\n", failures);
    }

    private void ResetHotkeys_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.Settings.Hotkeys = new HotkeyOptions();
        LoadControls();
        _viewModel.Save();
        var failures = _registerHotkeys();
        HotkeyStatus.Text = failures.Count == 0 ? Strings.DefaultsRestored : Strings.HotkeyConflicts + string.Join("\n", failures);
    }

    private void OpenProvider_Click(object sender, RoutedEventArgs e)
    {
        var provider = Selected(ProviderBox);
        var url = CustomUrlBox.Text.Trim();
        if (provider == "Custom URL" && (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != "http" && uri.Scheme != "https")))
        {
            SaveStatus.Text = Strings.InvalidUrl;
            return;
        }
        _viewModel.Settings.Content.Provider = provider;
        _viewModel.Settings.Content.CustomUrl = url;
        _viewModel.Save();
        _openProvider(provider);
    }

    private void Done_Click(object sender, RoutedEventArgs e) { SaveControls(); Close(); }
}
