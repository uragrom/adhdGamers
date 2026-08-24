using System.Windows;
using FocusScroll.Services;
using FocusScroll.Localization;

namespace FocusScroll.Views;

public partial class FirstRunWindow : Window
{
    private readonly SettingsService _settings;
    private readonly Action _completed;
    private int _page;
    private readonly (string Title, string Body, string? Hotkey)[] _pages =
    {
        (Strings.Onboarding1Title, Strings.Onboarding1Body, null),
        (Strings.Onboarding2Title, Strings.Onboarding2Body, "Ctrl + Shift + Space"),
        (Strings.Onboarding3Title, Strings.Onboarding3Body, "Alt + ↓  ·  Alt + ↑  ·  Alt + P  ·  Alt + M"),
        (Strings.Onboarding4Title, Strings.Onboarding4Body, "Ctrl + Shift + M")
    };

    public FirstRunWindow(SettingsService settings, Action completed)
    {
        InitializeComponent();
        _settings = settings;
        _completed = completed;
        Render();
    }

    private void Render()
    {
        var page = _pages[_page];
        StepLabel.Text = $"{_page + 1} / {_pages.Length}";
        TitleLabel.Text = page.Title;
        BodyLabel.Text = page.Body;
        HotkeyPanel.Visibility = page.Hotkey is null ? Visibility.Collapsed : Visibility.Visible;
        HotkeyLabel.Text = page.Hotkey ?? string.Empty;
        BackButton.Visibility = _page == 0 ? Visibility.Hidden : Visibility.Visible;
        NextButton.Content = _page == _pages.Length - 1 ? Strings.OpenTikTok : Strings.Next;
    }

    private void Back_Click(object sender, RoutedEventArgs e) { if (_page > 0) { _page--; Render(); } }
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_page < _pages.Length - 1) { _page++; Render(); return; }
        _settings.Current.OnboardingCompleted = true;
        _settings.Save();
        Close();
        _completed();
    }
}
