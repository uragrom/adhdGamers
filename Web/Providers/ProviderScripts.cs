namespace FocusScroll.Web.Providers;

internal static class ProviderScripts
{
    internal const string Next = """
        (() => window.__focusScrollNavigate?.(1) ?? false)();
        """;

    internal const string Previous = """
        (() => window.__focusScrollNavigate?.(-1) ?? false)();
        """;

    internal const string NavigationBootstrap = """
        (() => {
          window.__focusScrollNavigate = direction => {
            const visibleVideos = [...document.querySelectorAll('video')]
              .map(video => ({ video, rect: video.getBoundingClientRect() }))
              .filter(item => item.rect.width > 40 && item.rect.height > 40)
              .sort((a, b) => a.rect.top - b.rect.top);
            const center = innerHeight / 2;
            let current = null;
            if (visibleVideos.length) {
              current = visibleVideos.reduce((best, item) =>
                Math.abs((item.rect.top + item.rect.bottom) / 2 - center) < Math.abs((best.rect.top + best.rect.bottom) / 2 - center) ? item : best);
              const index = visibleVideos.indexOf(current);
              const candidate = visibleVideos[index + direction];
              if (candidate) {
                candidate.video.scrollIntoView({ behavior: 'smooth', block: 'center', inline: 'nearest' });
                return true;
              }
            }

            let node = current?.video || document.elementFromPoint(innerWidth / 2, innerHeight / 2);
            let scroller = null;
            while (node && node !== document.documentElement) {
              const style = getComputedStyle(node);
              if (/(auto|scroll|overlay)/.test(style.overflowY) && node.scrollHeight > node.clientHeight + 40) {
                scroller = node;
                break;
              }
              node = node.parentElement;
            }
            scroller ||= document.scrollingElement || document.documentElement;
            const before = scroller.scrollTop;
            const distance = Math.max((scroller.clientHeight || innerHeight) * 0.92, 480) * direction;
            scroller.scrollBy({ top: distance, behavior: 'smooth' });
            setTimeout(() => {
              if (Math.abs(scroller.scrollTop - before) < 2) {
                window.scrollBy({ top: Math.max(innerHeight * 0.92, 480) * direction, behavior: 'smooth' });
                window.chrome.webview.postMessage(direction > 0 ? 'next-native' : 'previous-native');
              }
            }, 120);
            return true;
          };
        })();
        """;

    internal const string TogglePause = """
        (() => {
          const videos = [...document.querySelectorAll('video')];
          const video = videos.find(v => { const r=v.getBoundingClientRect(); return r.bottom>0 && r.top<innerHeight && r.width>0; }) || videos[0];
          if (!video) { document.dispatchEvent(new KeyboardEvent('keydown', {key:' ',code:'Space',bubbles:true})); return false; }
          if (video.paused) video.play().catch(() => {}); else video.pause();
          return video.paused;
        })();
        """;

    internal const string ToggleMute = """
        (() => {
          const videos = [...document.querySelectorAll('video')];
          const target = videos.find(v => { const r=v.getBoundingClientRect(); return r.bottom>0 && r.top<innerHeight; }) || videos[0];
          const muted = target ? !target.muted : true;
          videos.forEach(v => v.muted = muted);
          return muted;
        })();
        """;
}
