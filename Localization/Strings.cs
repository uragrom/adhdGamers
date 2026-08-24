using System.Globalization;
using FocusScroll.Models;

namespace FocusScroll.Localization;

public static class Strings
{
    public static bool IsRussian { get; } = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ru", StringComparison.OrdinalIgnoreCase)
        || CultureInfo.InstalledUICulture.TwoLetterISOLanguageName.Equals("ru", StringComparison.OrdinalIgnoreCase);
    private static string T(string ru, string en) => IsRussian ? ru : en;

    public static string AppName => "FocusScroll";
    public static string ShortFormBrowser => T("Короткие видео без отрыва от игры", "Short-form browser");
    public static string Back => T("Назад", "Back");
    public static string Forward => T("Вперёд", "Forward");
    public static string Home => T("Главная", "Home");
    public static string Reload => T("Обновить", "Reload");
    public static string Sound => T("Звук", "Sound");
    public static string Settings => T("Настройки", "Settings");
    public static string Hide => T("Скрыть", "Hide");
    public static string HideTip => T("Скрыть FocusScroll", "Hide FocusScroll");
    public static string Starting => T("Запуск…", "Starting…");
    public static string Loading => T("Загрузка страницы…", "Loading page…");
    public static string Ready => T("Готово", "Ready");
    public static string NavigationError => T("Не удалось открыть страницу", "Navigation error");
    public static string WebViewStopped => T("Процесс WebView остановлен — нажмите «Обновить»", "WebView process stopped — reload to restart");
    public static string WebViewMissing => T("Требуется WebView2 Runtime", "WebView2 Runtime is required");
    public static string WebViewMissingBody => T("Установите Microsoft Edge WebView2 Runtime и перезапустите FocusScroll.", "Install Microsoft Edge WebView2 Runtime, then restart FocusScroll.");
    public static string OpenDownloadPage => T("Открыть страницу загрузки", "Open download page");
    public static string ModeHotkeys => T("ТОЛЬКО ХОТКЕИ · СКВОЗНОЙ РЕЖИМ", "HOTKEYS · PASS-THROUGH");
    public static string ModePass => T("СКВОЗНОЙ РЕЖИМ", "PASS-THROUGH");
    public static string ModeInteractive => T("ИНТЕРАКТИВНЫЙ РЕЖИМ", "INTERACTIVE");

    public static string SettingsWindowTitle => T("Настройки FocusScroll", "FocusScroll Settings");
    public static string SettingsHeader => T("Настройки", "Settings");
    public static string SettingsSubtitle => T("Настройте программу под себя — изменения сохраняются автоматически", "Make FocusScroll yours — changes are saved automatically");
    public static string LocalOnly => T("Локально и безопасно", "Local and safe");
    public static string SavedLocally => T("Настройки хранятся только на этом компьютере", "Settings are stored only on this PC");
    public static string SavedAt => T("Сохранено: {0}", "Saved: {0}");
    public static string Done => T("Готово", "Done");
    public static string General => T("Основное", "General");
    public static string Appearance => T("Внешний вид", "Appearance");
    public static string Hotkeys => T("Горячие клавиши", "Hotkeys");
    public static string Behavior => T("Поведение", "Behavior");
    public static string Content => T("Контент", "Content");
    public static string Audio => T("Звук", "Audio");
    public static string Advanced => T("Дополнительно", "Advanced");
    public static string About => T("О программе", "About");

    public static string GeneralTitle => T("Начало работы", "Getting started");
    public static string GeneralDescription => T("Здесь находятся основные параметры запуска и простая памятка по управлению.", "Startup options and a simple controls cheat sheet live here.");
    public static string StartMinimized => T("Запускать скрытым в системном трее", "Start minimized to the system tray");
    public static string StartWithWindows => T("Запускать вместе с Windows", "Launch with Windows");
    public static string CloseToTray => T("При закрытии сворачивать в трей", "Closing hides to tray");
    public static string QuickControls => T("Как пользоваться", "How to use it");
    public static string QuickControlsBody => T("Ctrl + Shift + Space — показать или скрыть окно\nAlt + ↓ / Alt + ↑ — следующий или предыдущий ролик\nAlt + P — пауза или воспроизведение\nAlt + M — включить или выключить звук\nCtrl + Shift + M — разрешить или запретить взаимодействие мышью", "Ctrl + Shift + Space — show or hide\nAlt + ↓ / Alt + ↑ — next or previous video\nAlt + P — pause or play\nAlt + M — mute or unmute\nCtrl + Shift + M — enable or disable mouse interaction");
    public static string Safety => T("Безопасно для игр", "Game-safe by design");
    public static string SafetyBody => T("FocusScroll — отдельное окно. Программа не внедряется в игру, не читает её память и не устанавливает драйверы. Для отображения поверх игры используйте режим «Оконный без рамки».", "FocusScroll is a separate window. It never injects into games, reads game memory, or installs drivers. Use Borderless Windowed mode to display it above a game.");

    public static string AppearanceTitle => T("Окно и расположение", "Window and position");
    public static string AppearanceDescription => T("Выберите удобный размер и место появления окна.", "Choose a comfortable size and where the window appears.");
    public static string WindowSize => T("Размер окна", "Window size");
    public static string Width => T("Ширина, px", "Width, px");
    public static string Height => T("Высота, px", "Height, px");
    public static string Opacity => T("Прозрачность окна", "Window opacity");
    public static string Position => T("Положение", "Position");
    public static string Side => T("Сторона экрана", "Screen side");
    public static string Right => T("Справа", "Right");
    public static string Left => T("Слева", "Left");
    public static string CenterVertically => T("Центрировать по вертикали", "Center vertically");
    public static string RememberPosition => T("Запоминать положение после перетаскивания", "Remember dragged position");
    public static string Animation => T("Анимация", "Animation");
    public static string SlideAnimation => T("Плавно показывать окно", "Slide window into view");
    public static string AnimationDuration => T("Длительность, мс", "Duration, ms");

    public static string HotkeysTitle => T("Управление сочетаниями", "Keyboard combinations");
    public static string HotkeysDescription => T("FocusScroll реагирует только на указанные сочетания. Обычные клавиши продолжают работать в игре.", "FocusScroll reacts only to these combinations. Ordinary keys continue to work in the game.");
    public static string BindingFormatHint => T("Формат: Ctrl + Shift + Space или Alt + Down", "Format: Ctrl + Shift + Space or Alt + Down");
    public static string ShowHide => T("Показать / скрыть окно", "Show / hide window");
    public static string NextVideo => T("Следующий ролик", "Next video");
    public static string PreviousVideo => T("Предыдущий ролик", "Previous video");
    public static string PlayPause => T("Пауза / воспроизведение", "Play / pause");
    public static string Mute => T("Включить / выключить звук", "Mute / unmute");
    public static string BackgroundInteractive => T("Сквозной / интерактивный режим", "Background-only / interactive");
    public static string FocusOverlay => T("Перевести фокус в FocusScroll", "Focus overlay");
    public static string ApplyHotkeys => T("Применить сочетания", "Apply hotkeys");
    public static string ResetDefaults => T("Вернуть стандартные", "Reset defaults");
    public static string InvalidHotkeys => T("Проверьте формат одного или нескольких сочетаний.", "One or more hotkeys are invalid.");
    public static string DuplicateHotkeys => T("Два действия используют одно сочетание.", "Two actions use the same hotkey.");
    public static string HotkeysRegistered => T("Все сочетания успешно зарегистрированы.", "All hotkeys registered.");
    public static string DefaultsRestored => T("Стандартные сочетания восстановлены.", "Defaults restored.");
    public static string HotkeyConflicts => T("Не удалось зарегистрировать:\n", "Conflicts:\n");

    public static string BehaviorTitle => T("Поведение во время игры", "Behavior while gaming");
    public static string BehaviorDescription => T("Рекомендуемый сквозной режим оставляет управление у игры.", "Recommended pass-through mode keeps the game in control.");
    public static string BackgroundOnly => T("Только горячие клавиши — все обычные нажатия и мышь проходят в игру", "Hotkeys only — pass ordinary keyboard and mouse input to the game");
    public static string BackgroundOnlyHint => T("Рекомендуется: окно видно, но оно не получает фокус. Управляйте роликами сочетаниями Alt + …", "Recommended: the window stays visible but never takes focus. Control videos with Alt + … combinations.");
    public static string AlwaysOnTop => T("Показывать поверх других окон", "Always on top");
    public static string RestoreFocus => T("Возвращать фокус предыдущему окну после скрытия", "Restore the previous window after hiding");
    public static string PauseWhenHidden => T("Ставить ролик на паузу при скрытии", "Pause video when hidden");
    public static string MuteWhenHidden => T("Выключать звук при скрытии", "Mute video when hidden");
    public static string UnmuteWhenShown => T("Включать звук при показе", "Unmute automatically when shown");
    public static string HideTaskbar => T("Не показывать overlay на панели задач", "Hide overlay from taskbar");
    public static string HideAltTab => T("Не показывать overlay в Alt + Tab", "Hide overlay from Alt+Tab");
    public static string Monitor => T("На каком мониторе показывать", "Display monitor");
    public static string ActiveApplication => T("Монитор активной игры", "Active application monitor");
    public static string Primary => T("Основной монитор", "Primary monitor");
    public static string Preferred => T("Выбранный монитор", "Preferred monitor");

    public static string ContentTitle => T("Сайт с роликами", "Video website");
    public static string ContentDescription => T("Выберите готовый сервис или укажите собственную веб-страницу.", "Choose a supported service or enter your own webpage.");
    public static string Provider => T("Сервис", "Provider");
    public static string CustomUrl => T("Собственный адрес", "Custom URL");
    public static string CustomUrlHint => T("Например: https://example.com/", "For example: https://example.com/");
    public static string OpenProvider => T("Открыть выбранный сайт", "Open selected website");
    public static string CredentialsHint => T("Вход выполняется внутри WebView2. FocusScroll не видит и не сохраняет ваш пароль.", "Sign-in happens inside WebView2. FocusScroll never sees or stores your password.");
    public static string InvalidUrl => T("Введите корректный адрес, начинающийся с http:// или https://", "Enter a valid http:// or https:// URL");

    public static string AudioTitle => T("Звук роликов", "Video audio");
    public static string AudioDescription => T("Эти параметры влияют только на видео внутри FocusScroll.", "These options affect only videos inside FocusScroll.");
    public static string Muted => T("Звук выключен", "Muted");
    public static string Volume => T("Громкость роликов", "Video volume");
    public static string AudioHint => T("Системная громкость и звук игры никогда не изменяются.", "System and game volume are never changed.");

    public static string AdvancedTitle => T("Дополнительные параметры", "Advanced options");
    public static string AdvancedDescription => T("Меняйте эти настройки, только если понимаете их назначение.", "Change these options only when you need them.");
    public static string ClickThrough => T("Пропускать клики мыши сквозь окно", "Pass mouse clicks through the window");
    public static string ShowIndicator => T("Показывать индикатор текущего режима", "Show current mode indicator");
    public static string HorizontalOffset => T("Отступ от края по горизонтали", "Horizontal edge offset");
    public static string VerticalOffset => T("Смещение по вертикали", "Vertical offset");
    public static string SecurityHint => T("Программа не использует keyboard hook, внедрение в процессы, чтение памяти, захват экрана или постоянный опрос.", "No keyboard hook, process injection, memory access, screen capture, or polling loop is used.");

    public static string AboutTitle => T("FocusScroll 1.0", "FocusScroll 1.0");
    public static string AboutSubtitle => T("Лёгкое локальное окно для коротких пауз между матчами.", "A lightweight local window for short breaks.");
    public static string Privacy => T("Конфиденциальность", "Privacy");
    public static string PrivacyBody => T("Нет собственного сервера, телеметрии, журнала адресов или записи нажатий. Сеть используется только сайтами внутри WebView2.", "No custom backend, telemetry, URL logging, or keylogging. Network access is used only by websites inside WebView2.");
    public static string FullscreenWarning => T("Настоящий Exclusive Fullscreen не поддерживается. В игре выберите «Оконный без рамки» или обычный оконный режим.", "Exclusive fullscreen is not supported. Use Borderless Windowed or Windowed mode.");

    public static string TrayShow => T("Показать FocusScroll", "Show FocusScroll");
    public static string TrayHide => T("Скрыть", "Hide");
    public static string TrayInteraction => T("Сквозной / интерактивный режим", "Background-only / interactive");
    public static string TrayMute => T("Включить / выключить звук", "Mute / unmute");
    public static string TrayRestart => T("Обновить страницу", "Reload page");
    public static string TrayExit => T("Выход", "Exit");
    public static string AlreadyRunning => T("FocusScroll уже запущен и находится в системном трее.", "FocusScroll is already running in the system tray.");
    public static string HotkeyConflictTitle => T("Конфликт горячих клавиш", "Hotkey conflict");
    public static string InvalidBinding => T("неверное сочетание", "invalid binding");

    public static string Welcome => T("Добро пожаловать", "Welcome");
    public static string Next => T("Далее", "Next");
    public static string OnboardingBack => T("Назад", "Back");
    public static string OpenTikTok => T("Открыть TikTok", "Open TikTok");
    public static string Onboarding1Title => "FocusScroll";
    public static string Onboarding1Body => T("Смотрите короткие ролики во время ожидания — без телефона и без вмешательства в игру.", "Short videos while you wait — without reaching for your phone or touching the game process.");
    public static string Onboarding2Title => T("Показывайте одним сочетанием", "Open it anywhere");
    public static string Onboarding2Body => T("Это глобальное сочетание показывает или скрывает отдельное окно FocusScroll.", "This global shortcut shows or hides the separate FocusScroll window.");
    public static string Onboarding3Title => T("Управляйте, не отвлекаясь", "Control by combinations");
    public static string Onboarding3Body => T("Только заданные сочетания управляют роликами. Обычные Esc, стрелки, Space и M программа не перехватывает.", "Only registered combinations control videos. Ordinary Esc, arrows, Space and M are never intercepted.");
    public static string Onboarding4Title => T("Безопасный вход", "Sign in safely");
    public static string Onboarding4Body => T("TikTok откроется в обычном профиле WebView2. Cookies останутся на компьютере, а FocusScroll никогда не читает пароль. Ctrl + Shift + M временно включает управление мышью.", "TikTok opens in a normal WebView2 profile. Cookies stay on this PC and FocusScroll never reads your password. Ctrl + Shift + M temporarily enables mouse interaction.");

    public static string ActionName(HotkeyAction action) => action switch
    {
        HotkeyAction.ToggleOverlay => ShowHide,
        HotkeyAction.Next => NextVideo,
        HotkeyAction.Previous => PreviousVideo,
        HotkeyAction.Pause => PlayPause,
        HotkeyAction.Mute => Mute,
        HotkeyAction.ToggleInteraction => BackgroundInteractive,
        HotkeyAction.FocusOverlay => FocusOverlay,
        HotkeyAction.Reload => Reload,
        _ => action.ToString()
    };
}
