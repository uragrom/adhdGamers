using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.IO;
using System.Text.Json;
using FocusScroll.Models;
using FocusScroll.Services;
using FocusScroll.Web.Providers;
using FocusScroll.Localization;

namespace FocusScroll.Web;

public sealed class WebContentController
{
    private readonly WebView2 _webView;
    private readonly SettingsService _settingsService;
    private readonly Dictionary<string, IContentProvider> _providers;
    private IContentProvider _provider;
    private bool _initialized;

    public event EventHandler<string>? StatusChanged;
    public bool IsInitialized => _initialized;
    public IContentProvider CurrentProvider => _provider;

    public WebContentController(WebView2 webView, SettingsService settingsService)
    {
        _webView = webView;
        _settingsService = settingsService;
        var all = new IContentProvider[] { new TikTokProvider(), new YouTubeShortsProvider(), new CustomWebProvider() };
        _providers = all.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
        _provider = ResolveProvider(settingsService.Current.Content.Provider);
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        try
        {
            Directory.CreateDirectory(_settingsService.WebViewProfilePath);
            var options = new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required");
            var environment = await CoreWebView2Environment.CreateAsync(null, _settingsService.WebViewProfilePath, options);
            await _webView.EnsureCoreWebView2Async(environment);
            var settings = _webView.CoreWebView2.Settings;
            settings.AreDefaultContextMenusEnabled = true;
            settings.AreDevToolsEnabled = false;
            settings.IsStatusBarEnabled = false;
            settings.IsZoomControlEnabled = false;
            settings.AreBrowserAcceleratorKeysEnabled = true;
            var muted = _settingsService.Current.Audio.Muted.ToString().ToLowerInvariant();
            var volume = _settingsService.Current.Audio.Volume.ToString(System.Globalization.CultureInfo.InvariantCulture);
            await _webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync($$"""
                (() => {
                  {{ProviderScripts.NavigationBootstrap}}
                  window.__focusScrollMuted = {{muted}};
                  window.__focusScrollVolume = {{volume}};
                  const applyAudio = root => {
                    const videos = root?.querySelectorAll ? root.querySelectorAll('video') : [];
                    videos.forEach(v => { v.muted = window.__focusScrollMuted; v.volume = window.__focusScrollVolume; });
                  };
                  document.addEventListener('DOMContentLoaded', () => {
                    applyAudio(document);
                    new MutationObserver(entries => entries.forEach(e => e.addedNodes.forEach(applyAudio)))
                      .observe(document.documentElement, { childList: true, subtree: true });
                  });
                })();
                """);
            _webView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            _webView.CoreWebView2.NavigationStarting += (_, _) => StatusChanged?.Invoke(this, Strings.Loading);
            _webView.CoreWebView2.NavigationCompleted += (_, args) =>
            {
                StatusChanged?.Invoke(this, args.IsSuccess ? Strings.Ready : Strings.NavigationError);
                if (args.IsSuccess) _ = ApplyAudioStateAsync();
            };
            _webView.CoreWebView2.ProcessFailed += (_, _) => StatusChanged?.Invoke(this, Strings.WebViewStopped);
            _initialized = true;
            NavigateHome();
            await ApplyAudioStateAsync();
        }
        catch (WebView2RuntimeNotFoundException)
        {
            StatusChanged?.Invoke(this, Strings.WebViewMissing);
            throw;
        }
    }

    public void SelectProvider(string name, bool navigate = true)
    {
        _provider = ResolveProvider(name);
        _settingsService.Current.Content.Provider = _provider.Name;
        _settingsService.Save();
        if (navigate && _initialized) NavigateHome();
    }

    private IContentProvider ResolveProvider(string? name) =>
        name is not null && _providers.TryGetValue(name, out var provider) ? provider : _providers["TikTok"];

    public void NavigateHome()
    {
        if (!_initialized) return;
        _webView.CoreWebView2.Navigate(_provider.GetHomeUri(_settingsService.Current.Content.CustomUrl).AbsoluteUri);
    }

    public void Navigate(string url)
    {
        if (!_initialized) return;
        var provider = new CustomWebProvider();
        _webView.CoreWebView2.Navigate(provider.GetHomeUri(url).AbsoluteUri);
    }

    public void Back() { if (_initialized && _webView.CoreWebView2.CanGoBack) _webView.CoreWebView2.GoBack(); }
    public void Forward() { if (_initialized && _webView.CoreWebView2.CanGoForward) _webView.CoreWebView2.GoForward(); }
    public void Reload() { if (_initialized) _webView.CoreWebView2.Reload(); }
    public Task NextAsync() => ExecuteAsync(_provider.NextScript);
    public Task PreviousAsync() => ExecuteAsync(_provider.PreviousScript);
    public Task TogglePauseAsync() => ExecuteAsync(_provider.TogglePauseScript);

    public async Task ToggleMuteAsync()
    {
        _settingsService.Current.Audio.Muted = !_settingsService.Current.Audio.Muted;
        _settingsService.Save();
        await SetMutedAsync(_settingsService.Current.Audio.Muted);
    }

    public Task PauseAsync() => ExecuteAsync("document.querySelectorAll('video').forEach(v => v.pause()); true;");
    public Task SetMutedAsync(bool muted) => ExecuteAsync($"window.__focusScrollMuted = {muted.ToString().ToLowerInvariant()}; document.querySelectorAll('video').forEach(v => v.muted = window.__focusScrollMuted); true;");
    public Task SetVolumeAsync(double volume)
    {
        var value = Math.Clamp(volume, 0, 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return ExecuteAsync($"window.__focusScrollVolume = {value}; document.querySelectorAll('video').forEach(v => v.volume = window.__focusScrollVolume); true;");
    }

    public async Task ApplyAudioStateAsync()
    {
        await SetMutedAsync(_settingsService.Current.Audio.Muted);
        await SetVolumeAsync(_settingsService.Current.Audio.Volume);
    }

    private async Task ExecuteAsync(string script)
    {
        if (!_initialized) return;
        try { await _webView.CoreWebView2.ExecuteScriptAsync(script); }
        catch (InvalidOperationException) { }
        catch (System.Runtime.InteropServices.COMException) { }
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        string command;
        try { command = e.TryGetWebMessageAsString(); }
        catch { return; }
        switch (command)
        {
            case "next-native": _ = DispatchArrowAsync(true); break;
            case "previous-native": _ = DispatchArrowAsync(false); break;
        }
    }

    private async Task DispatchArrowAsync(bool down)
    {
        if (!_initialized) return;
        var key = down ? "ArrowDown" : "ArrowUp";
        var virtualKey = down ? 40 : 38;
        try
        {
            var keyDown = JsonSerializer.Serialize(new { type = "keyDown", key, code = key, windowsVirtualKeyCode = virtualKey, nativeVirtualKeyCode = virtualKey });
            var keyUp = JsonSerializer.Serialize(new { type = "keyUp", key, code = key, windowsVirtualKeyCode = virtualKey, nativeVirtualKeyCode = virtualKey });
            await _webView.CoreWebView2.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent", keyDown);
            await _webView.CoreWebView2.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent", keyUp);
        }
        catch (InvalidOperationException) { }
        catch (System.Runtime.InteropServices.COMException) { }
    }

}
