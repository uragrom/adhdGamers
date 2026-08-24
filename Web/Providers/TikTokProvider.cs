namespace FocusScroll.Web.Providers;

public sealed class TikTokProvider : IContentProvider
{
    public string Name => "TikTok";
    public Uri GetHomeUri(string? customUrl = null) => new("https://www.tiktok.com/");
    public string NextScript => ProviderScripts.Next;
    public string PreviousScript => ProviderScripts.Previous;
    public string TogglePauseScript => ProviderScripts.TogglePause;
    public string ToggleMuteScript => ProviderScripts.ToggleMute;
}
