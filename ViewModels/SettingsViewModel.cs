using FocusScroll.Models;
using FocusScroll.Services;

namespace FocusScroll.ViewModels;

public sealed class SettingsViewModel
{
    public SettingsService Service { get; }
    public AppSettings Settings => Service.Current;
    public SettingsViewModel(SettingsService service) => Service = service;
    public void Save() => Service.Save();
}
