namespace FocusScroll.Web.Providers;

public sealed class CustomWebProvider : IContentProvider
{
    public string Name => "Custom URL";

    public Uri GetHomeUri(string? customUrl = null)
    {
        if (!Uri.TryCreate(customUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return new Uri("https://www.tiktok.com/");
        return uri;
    }

    public string NextScript => ProviderScripts.Next;
    public string PreviousScript => ProviderScripts.Previous;
    public string TogglePauseScript => ProviderScripts.TogglePause;
    public string ToggleMuteScript => ProviderScripts.ToggleMute;
}
