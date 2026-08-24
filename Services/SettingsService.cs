using System.IO;
using System.Text.Json;
using FocusScroll.Models;

namespace FocusScroll.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly object _sync = new();
    public string AppDataDirectory { get; }
    public string SettingsPath => Path.Combine(AppDataDirectory, "settings.json");
    public string WebViewProfilePath => Path.Combine(AppDataDirectory, "WebView2Profile");
    public AppSettings Current { get; private set; } = new();

    public SettingsService(string? appDataDirectory = null)
    {
        AppDataDirectory = appDataDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FocusScroll");
    }

    public AppSettings Load()
    {
        var needsMigrationSave = false;
        try
        {
            Directory.CreateDirectory(AppDataDirectory);
            if (File.Exists(SettingsPath))
            {
                Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath), JsonOptions) ?? new AppSettings();
                needsMigrationSave = Current.SchemaVersion < 3;
            }
        }
        catch
        {
            Current = new AppSettings();
        }
        Normalize(Current);
        if (needsMigrationSave) Save();
        return Current;
    }

    public void Save()
    {
        lock (_sync)
        {
            Directory.CreateDirectory(AppDataDirectory);
            var temp = SettingsPath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(Current, JsonOptions));
            File.Move(temp, SettingsPath, true);
        }
    }

    private static void Normalize(AppSettings settings)
    {
        settings.Overlay ??= new OverlayOptions();
        settings.Animation ??= new AnimationOptions();
        settings.Behavior ??= new BehaviorOptions();
        settings.Monitor ??= new MonitorOptions();
        settings.Content ??= new ContentOptions();
        settings.Hotkeys ??= new HotkeyOptions();
        settings.Audio ??= new AudioOptions();
        if (settings.SchemaVersion < 2)
        {
            if (Math.Abs(settings.Overlay.Width - 420) < 0.1) settings.Overlay.Width = 772;
            settings.Behavior.BackgroundControlOnly = true;
            settings.SchemaVersion = 2;
        }
        if (settings.SchemaVersion < 3)
        {
            if (settings.Hotkeys.Pause.Replace(" ", "").Equals("Alt+Space", StringComparison.OrdinalIgnoreCase))
                settings.Hotkeys.Pause = "Alt + P";
            settings.SchemaVersion = 3;
        }
        settings.Overlay.Width = Math.Clamp(settings.Overlay.Width, 300, 1600);
        settings.Overlay.Height = Math.Clamp(settings.Overlay.Height, 500, 1600);
        settings.Overlay.Opacity = Math.Clamp(settings.Overlay.Opacity, .3, 1);
        settings.Animation.DurationMs = Math.Clamp(settings.Animation.DurationMs, 0, 1000);
        settings.Audio.Volume = Math.Clamp(settings.Audio.Volume, 0, 1);
    }
}
