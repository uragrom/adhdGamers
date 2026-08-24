namespace FocusScroll.Web.Providers;

public sealed class YouTubeShortsProvider : IContentProvider
{
    public string Name => "YouTube Shorts";
    public Uri GetHomeUri(string? customUrl = null) => new("https://www.youtube.com/shorts/");
    public string NextScript => ProviderScripts.Next;
    public string PreviousScript => ProviderScripts.Previous;
    public string TogglePauseScript => ProviderScripts.TogglePause;
    public string ToggleMuteScript => ProviderScripts.ToggleMute;
}
