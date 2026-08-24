using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FocusScroll.ViewModels;

public sealed class OverlayViewModel : INotifyPropertyChanged
{
    private string _status = Localization.Strings.Starting;
    private string _mode = Localization.Strings.ModeInteractive;
    public string Status { get => _status; set { _status = value; OnChanged(); } }
    public string Mode { get => _mode; set { _mode = value; OnChanged(); } }
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
