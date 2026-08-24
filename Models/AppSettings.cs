namespace FocusScroll.Models;

public sealed class AppSettings
{
    public int SchemaVersion { get; set; } = 3;
    public bool OnboardingCompleted { get; set; }
    public OverlayOptions Overlay { get; set; } = new();
    public AnimationOptions Animation { get; set; } = new();
    public BehaviorOptions Behavior { get; set; } = new();
    public MonitorOptions Monitor { get; set; } = new();
    public ContentOptions Content { get; set; } = new();
    public HotkeyOptions Hotkeys { get; set; } = new();
    public AudioOptions Audio { get; set; } = new();
}

public sealed class OverlayOptions
{
    public double Width { get; set; } = 772;
    public double Height { get; set; } = 780;
    public string Side { get; set; } = "Right";
    public double Opacity { get; set; } = 1.0;
    public bool AlwaysOnTop { get; set; } = true;
    public bool ClickThrough { get; set; }
    public double BorderRadius { get; set; } = 14;
    public double OffsetX { get; set; } = 18;
    public double OffsetY { get; set; }
    public bool CenterVertically { get; set; } = true;
    public bool RememberPosition { get; set; }
    public double LastLeft { get; set; }
    public double LastTop { get; set; }
    public bool ShowModeIndicator { get; set; } = true;
    public bool AutoHideControls { get; set; } = true;
}

public sealed class AnimationOptions
{
    public bool Enabled { get; set; } = true;
    public int DurationMs { get; set; } = 190;
}

public sealed class BehaviorOptions
{
    public bool BackgroundControlOnly { get; set; } = true;
    public bool RestorePreviousWindow { get; set; } = true;
    public bool PauseWhenHidden { get; set; } = true;
    public bool MuteWhenHidden { get; set; } = true;
    public bool UnmuteWhenShown { get; set; }
    public bool HideFromTaskbar { get; set; } = true;
    public bool HideFromAltTab { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public bool StartMinimized { get; set; }
    public bool MinimizeToTray { get; set; } = true;
}

public sealed class MonitorOptions
{
    public string Mode { get; set; } = "ActiveApplication";
    public int PreferredMonitor { get; set; }
}

public sealed class ContentOptions
{
    public string Provider { get; set; } = "TikTok";
    public string CustomUrl { get; set; } = "https://www.tiktok.com/";
    public bool RememberLastWebsite { get; set; } = true;
}

public sealed class HotkeyOptions
{
    public string ToggleOverlay { get; set; } = "Ctrl + Shift + Space";
    public string Next { get; set; } = "Alt + Down";
    public string Previous { get; set; } = "Alt + Up";
    public string Pause { get; set; } = "Alt + P";
    public string Mute { get; set; } = "Alt + M";
    public string ToggleInteraction { get; set; } = "Ctrl + Shift + M";
    public string FocusOverlay { get; set; } = "Ctrl + Shift + F";
    public string Reload { get; set; } = "Ctrl + Shift + R";
}

public sealed class AudioOptions
{
    public bool Muted { get; set; }
    public double Volume { get; set; } = 1.0;
}
