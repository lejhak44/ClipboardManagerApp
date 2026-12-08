using System.ComponentModel;
using System.Runtime.CompilerServices;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.ViewModels;

public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>A side menu entry; <paramref name="Id"/> is null for "All presets".</summary>
public sealed record GroupEntry(Guid? Id, string Name, int Count)
{
    public override string ToString() => Name; // what screen readers announce
}

/// <summary>A field card on the main screen.</summary>
public sealed class FieldViewModel : ObservableObject
{
    private bool _isRevealed;

    public FieldViewModel(CredentialField field, int index)
    {
        Field = field;
        Shortcut = index < 9 ? $"Ctrl+{index + 1}" : "";
    }

    public CredentialField Field { get; }
    public string Label => Field.Label;
    public string Value => Field.Value;
    public bool IsSecret => Field.IsSecret;
    public string Shortcut { get; }
    public bool IsEmpty => string.IsNullOrEmpty(Field.Value);

    public bool IsRevealed
    {
        get => _isRevealed;
        set
        {
            if (Set(ref _isRevealed, value))
            {
                OnPropertyChanged(nameof(DisplayValue));
                OnPropertyChanged(nameof(RevealIcon));
            }
        }
    }

    public string RevealIcon => IsRevealed ? "🙈" : "👁";

    public string DisplayValue =>
        IsEmpty ? Loc.T("Main.Field.Empty")
        : IsSecret && !IsRevealed ? new string('•', 10)
        : Field.Value;
}

/// <summary>An editable row in the preset editor.</summary>
public sealed class EditableField : ObservableObject
{
    private string _label;
    private string _value;
    private bool _isSecret;
    private bool _isRevealed;

    public EditableField(string label, string value, bool isSecret)
    {
        _label = label;
        _value = value;
        _isSecret = isSecret;
    }

    public string Label { get => _label; set => Set(ref _label, value); }
    public string Value { get => _value; set => Set(ref _value, value); }

    public bool IsSecret
    {
        get => _isSecret;
        set { if (Set(ref _isSecret, value)) OnPropertyChanged(nameof(ShowPlain)); }
    }

    public bool IsRevealed
    {
        get => _isRevealed;
        set
        {
            if (Set(ref _isRevealed, value))
            {
                OnPropertyChanged(nameof(ShowPlain));
                OnPropertyChanged(nameof(RevealIcon));
            }
        }
    }

    public string RevealIcon => IsRevealed ? "🙈" : "👁";

    /// <summary>True when the value should be shown as plain text instead of a password box.</summary>
    public bool ShowPlain => !IsSecret || IsRevealed;
}
