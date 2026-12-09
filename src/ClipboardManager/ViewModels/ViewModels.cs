using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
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

    // One-shot countdown that masks the value again. Runs on the UI thread, so the tick can set
    // IsRevealed directly. Created on first timed reveal; most fields are never revealed.
    private DispatcherTimer? _autoHideTimer;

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
            if (!value) StopAutoHide(); // hidden by hand, by the countdown or by code: nothing left to count down
            if (Set(ref _isRevealed, value))
            {
                OnPropertyChanged(nameof(DisplayValue));
                OnPropertyChanged(nameof(RevealIcon));
            }
        }
    }

    /// <summary>
    /// Shows the value. With <paramref name="autoHideAfter"/> it is masked again once that time has passed,
    /// counted from this call (a new reveal restarts the full time); with null it stays until hidden by hand.
    /// </summary>
    public void Reveal(TimeSpan? autoHideAfter)
    {
        IsRevealed = true;
        StopAutoHide();
        if (autoHideAfter is not { } delay) return;

        _autoHideTimer ??= CreateAutoHideTimer();
        _autoHideTimer.Interval = delay;
        _autoHideTimer.Start();
    }

    /// <summary>Cancels a pending auto-hide without changing whether the value is shown.</summary>
    public void StopAutoHide() => _autoHideTimer?.Stop();

    private DispatcherTimer CreateAutoHideTimer()
    {
        var timer = new DispatcherTimer();
        timer.Tick += (_, _) => IsRevealed = false; // also stops the timer, so it fires only once
        return timer;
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

    /// <summary>A new field (it gets a new id).</summary>
    public EditableField(string label, string value, bool isSecret) : this(Guid.NewGuid(), label, value, isSecret) { }

    private EditableField(Guid id, string label, string value, bool isSecret)
    {
        Id = id;
        _label = label;
        _value = value;
        _isSecret = isSecret;
    }

    /// <summary>An existing field, keeping its id so the saved preset can be compared with the old one.</summary>
    public static EditableField From(CredentialField field) => new(field.Id, field.Label, field.Value, field.IsSecret);

    /// <summary>The field to save: the label without surrounding spaces, the value exactly as typed.</summary>
    public CredentialField ToField() => new(Label.Trim(), Value, IsSecret) { Id = Id };

    public Guid Id { get; }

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

/// <summary>A row of the audit log list, with its text built for the current language.</summary>
public sealed record AuditRow(AuditEntry Entry, string When, string Icon, string Heading, string Summary)
{
    // What screen readers announce. An entry without details (a group created) ends at its heading.
    public override string ToString() => Summary.Length == 0 ? $"{When}, {Heading}" : $"{When}, {Heading}. {Summary}";
}
