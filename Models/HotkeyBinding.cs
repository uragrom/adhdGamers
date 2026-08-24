using System.Windows.Input;

namespace FocusScroll.Models;

public sealed class HotkeyBinding
{
    public bool Ctrl { get; set; }
    public bool Shift { get; set; }
    public bool Alt { get; set; }
    public bool Win { get; set; }
    public Key Key { get; set; }

    public HotkeyBinding Clone() => new() { Ctrl = Ctrl, Shift = Shift, Alt = Alt, Win = Win, Key = Key };

    public override string ToString()
    {
        var parts = new List<string>();
        if (Ctrl) parts.Add("Ctrl");
        if (Shift) parts.Add("Shift");
        if (Alt) parts.Add("Alt");
        if (Win) parts.Add("Win");
        parts.Add(Key == Key.None ? "None" : Key.ToString());
        return string.Join(" + ", parts);
    }

    public static bool TryParse(string? value, out HotkeyBinding binding)
    {
        binding = new HotkeyBinding();
        if (string.IsNullOrWhiteSpace(value)) return false;
        var parts = value.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        foreach (var part in parts)
        {
            if (part.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || part.Equals("Control", StringComparison.OrdinalIgnoreCase)) binding.Ctrl = true;
            else if (part.Equals("Shift", StringComparison.OrdinalIgnoreCase)) binding.Shift = true;
            else if (part.Equals("Alt", StringComparison.OrdinalIgnoreCase) || part.Equals("RightAlt", StringComparison.OrdinalIgnoreCase)) binding.Alt = true;
            else if (part.Equals("Win", StringComparison.OrdinalIgnoreCase) || part.Equals("Windows", StringComparison.OrdinalIgnoreCase)) binding.Win = true;
            else if (!Enum.TryParse(part.Replace(" ", ""), true, out Key key)) return false;
            else binding.Key = key;
        }
        return binding.Key != Key.None;
    }
}
