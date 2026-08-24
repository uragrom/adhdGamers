namespace FocusScroll.Web.Providers;

public interface IContentProvider
{
    string Name { get; }
    Uri GetHomeUri(string? customUrl = null);
    string NextScript { get; }
    string PreviousScript { get; }
    string TogglePauseScript { get; }
    string ToggleMuteScript { get; }
}
