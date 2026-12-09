using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ClipboardManager.Views;

/// <summary>
/// Makes a TextBox the editor of a whole-number setting, with the same rules everywhere in Settings: digits only (typed
/// or pasted), saved on Enter, on focus loss and when <see cref="Commit"/> is called (on close), and always showing the
/// saved value afterwards, so a number out of range shows the limit it was clamped to and an empty box the old value.
/// </summary>
public sealed class NumberBox
{
    private readonly TextBox _box;
    private readonly Func<int> _saved;
    private readonly Action<int> _save;

    /// <param name="saved">Reads the saved value.</param>
    /// <param name="save">Saves a typed value; the setting clamps it to its range.</param>
    public NumberBox(TextBox box, Func<int> saved, Action<int> save)
    {
        _box = box;
        _saved = saved;
        _save = save;

        // Digits only. Space doesn't raise TextInput in a TextBox, so it is blocked in PreviewKeyDown.
        box.PreviewTextInput += (_, e) => e.Handled = !e.Text.All(char.IsAsciiDigit);
        DataObject.AddPastingHandler(box, OnPasting);
        box.PreviewKeyDown += OnPreviewKeyDown;
        box.LostKeyboardFocus += (_, _) => Commit();
        ShowSaved();
    }

    /// <summary>Saves a changed number and shows the saved value. Safe to call more than once.</summary>
    public void Commit()
    {
        if (int.TryParse(_box.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value != _saved())
            _save(value);
        ShowSaved();
    }

    private void ShowSaved() => _box.Text = _saved().ToString(CultureInfo.InvariantCulture);

    private static void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text || text.Length == 0 || !text.All(char.IsAsciiDigit))
            e.CancelCommand();
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Space:
                e.Handled = true;
                break;
            case Key.Enter:
                // Save here, and keep the dialog's default button from also reacting to Enter.
                Commit();
                _box.SelectAll();
                e.Handled = true;
                break;
        }
    }
}
