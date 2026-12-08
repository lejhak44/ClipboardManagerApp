using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using ClipboardManager.Services;
using ClipboardManager.Models;
using ClipboardManager.ViewModels;

namespace ClipboardManager.Views;

public partial class PresetEditorWindow : Window, IHelpContext
{
    /// <summary>F1 opens Help on the topic for this window.</summary>
    public HelpTopic HelpTopic => HelpTopic.Presets;

    public static readonly string[] Palette =
    {
        "#DC2626", "#EA580C", "#D97706", "#16A34A", "#0891B2",
        "#2563EB", "#7C3AED", "#DB2777", "#475569", "#111827",
    };

    private readonly Preset? _existing;
    private readonly ObservableCollection<EditableField> _fields = new();

    // The validation error on screen, as a resource key, so it can be shown again in a new language.
    private string? _errorKey;

    /// <param name="newPresetGroupId">The group preselected for a new preset; an existing one keeps its own.</param>
    public PresetEditorWindow(Preset? existing, IReadOnlyList<PresetGroup> groups, Guid? newPresetGroupId)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        _existing = existing;

        SetResourceReference(TitleProperty, existing is null ? "Editor.Title.New" : "Editor.Title.Edit");
        UpdateTexts();
        LocalizationService.LanguageChanged += UpdateTexts;
        Closed += (_, _) => LocalizationService.LanguageChanged -= UpdateTexts;

        NameBox.Text = existing?.Name ?? "";
        NotesBox.Text = existing?.Notes ?? "";
        BuildGroupChoices(groups, existing is null ? newPresetGroupId : existing.GroupId);

        ColorList.ItemsSource = Palette;
        string color = existing?.Color ?? Palette[Random.Shared.Next(Palette.Length)];
        ColorList.SelectedItem = Palette.FirstOrDefault(c => c.Equals(color, StringComparison.OrdinalIgnoreCase)) ?? Palette[5];

        if (existing is null)
        {
            _fields.Add(new EditableField(Loc.T("Field.Email"), "", false));
            _fields.Add(new EditableField(Loc.T("Field.Password"), "", true));
        }
        else
        {
            foreach (var f in existing.Fields)
                _fields.Add(new EditableField(f.Label, f.Value, f.IsSecret));
        }
        FieldsList.ItemsSource = _fields;

        Loaded += (_, _) => NameBox.Focus();
    }

    /// <summary>The saved preset, set when the dialog returns true.</summary>
    public Preset? Result { get; private set; }

    private void BuildGroupChoices(IReadOnlyList<PresetGroup> groups, Guid? selected)
    {
        var none = AddGroupChoice(null);
        none.SetResourceReference(ContentControl.ContentProperty, "Editor.Group.None");
        none.IsChecked = true; // stays checked unless the selected group is found below
        foreach (var group in groups)
        {
            var choice = AddGroupChoice(group.Id);
            choice.Content = group.Name;
            if (group.Id == selected) choice.IsChecked = true;
        }
    }

    private RadioButton AddGroupChoice(Guid? groupId)
    {
        var choice = new RadioButton { GroupName = "PresetGroup", Tag = groupId, Style = (Style)FindResource("PillRadio") };
        GroupChoices.Children.Add(choice);
        return choice;
    }

    private Guid? ChosenGroupId =>
        GroupChoices.Children.OfType<RadioButton>().FirstOrDefault(c => c.IsChecked == true)?.Tag as Guid?;

    /// <summary>Header and error text; also called when the language changes (everything typed stays).</summary>
    private void UpdateTexts()
    {
        HeaderText.Text = _existing is null ? Loc.T("Editor.Header.New") : Loc.F("Editor.Header.Edit", _existing.Name);
        ErrorText.Text = _errorKey is null ? "" : Loc.T(_errorKey);
    }

    private void ShowError(string key)
    {
        _errorKey = key;
        UpdateTexts();
    }

    // New fields get labels in the active language; after that they are the user's own text.
    private void AddEmail_Click(object sender, RoutedEventArgs e) => _fields.Add(new EditableField(Loc.T("Field.Email"), "", false));
    private void AddUsername_Click(object sender, RoutedEventArgs e) => _fields.Add(new EditableField(Loc.T("Field.Username"), "", false));
    private void AddPassword_Click(object sender, RoutedEventArgs e) => _fields.Add(new EditableField(Loc.T("Field.Password"), "", true));
    private void AddCustom_Click(object sender, RoutedEventArgs e) => _fields.Add(new EditableField(Loc.T("Field.New"), "", false));

    private void RemoveField_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is EditableField f) _fields.Remove(f);
    }

    private void ToggleReveal_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is EditableField f) f.IsRevealed = !f.IsRevealed;
    }

    // PasswordBox.Password can't be data-bound, so it is synced by hand.
    private void Pwd_Sync(object sender, RoutedEventArgs e) => SyncPasswordBox(sender);
    private void Pwd_VisibleChanged(object sender, DependencyPropertyChangedEventArgs e) => SyncPasswordBox(sender);

    private static void SyncPasswordBox(object sender)
    {
        if (sender is PasswordBox pb && pb.DataContext is EditableField f && pb.Password != f.Value)
            pb.Password = f.Value;
    }

    private void Pwd_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox pb && pb.DataContext is EditableField f) f.Value = pb.Password;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        if (name.Length == 0)
        {
            ShowError("Editor.Error.NoName");
            NameBox.Focus();
            return;
        }
        if (_fields.Any(f => string.IsNullOrWhiteSpace(f.Label)))
        {
            ShowError("Editor.Error.NoFieldLabel");
            return;
        }

        Result = new Preset
        {
            Id = _existing?.Id ?? Guid.NewGuid(),
            Name = name,
            Color = ColorList.SelectedItem as string ?? Palette[5],
            Notes = NotesBox.Text.Trim(),
            GroupId = ChosenGroupId,
            Fields = _fields.Select(f => new CredentialField(f.Label.Trim(), f.Value, f.IsSecret)).ToList(),
        };
        DialogResult = true;
    }
}
