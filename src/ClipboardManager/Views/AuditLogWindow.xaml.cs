using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using ClipboardManager.Models;
using ClipboardManager.Services;
using ClipboardManager.ViewModels;

namespace ClipboardManager.Views;

/// <summary>
/// The audit log, newest first, with a search box, a filter by kind, and the details of the selected entry. Read only.
/// One window per app run (see <see cref="App.ShowAuditLog"/>); History limits it to one preset or group.
/// </summary>
public partial class AuditLogWindow : Window, IHelpContext
{
    /// <summary>F1 opens Help on the topic for this window.</summary>
    public HelpTopic HelpTopic => HelpTopic.AuditLog;

    private readonly AuditService _audit;
    private AuditKind? _kind;                 // null = all kinds
    private (Guid Id, string Name)? _item;    // History of one preset or group

    public AuditLogWindow(AuditService audit)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        _audit = audit;
        BuildKindChoices();

        _audit.Changed += Rebuild;
        LocalizationService.LanguageChanged += Rebuild;
        Closed += (_, _) =>
        {
            _audit.Changed -= Rebuild;
            LocalizationService.LanguageChanged -= Rebuild;
        };
        Rebuild();
    }

    /// <summary>Limits the list to entries about one item (also under its earlier names), or shows everything with null.</summary>
    public void ShowItem(Guid? id, string? name)
    {
        _item = id is { } i ? (i, name ?? "") : null;
        if (_item is not null)
        {
            // History shows the whole story of the item, whatever was searched or filtered before.
            SearchBox.Text = "";
            ((RadioButton)KindChoices.Children[0]).IsChecked = true;
        }
        Rebuild();
    }

    private void BuildKindChoices()
    {
        var style = (Style)FindResource("PillRadio");
        foreach (var kind in new AuditKind?[] { null, AuditKind.Preset, AuditKind.Group, AuditKind.Setting, AuditKind.Security })
        {
            var pill = new RadioButton { Style = style, GroupName = "AuditKind", Tag = kind, Padding = new Thickness(12, 6, 12, 6) };
            pill.SetResourceReference(ContentProperty, kind is null ? "Audit.Filter.All" : $"Audit.Filter.{kind}");
            pill.IsChecked = kind is null;
            pill.Checked += (_, _) =>
            {
                _kind = kind;
                Rebuild();
            };
            KindChoices.Children.Add(pill);
        }
    }

    /// <summary>Rebuilds the rows from the entries, the filters and the language, keeping the selection when it is still listed.</summary>
    private void Rebuild()
    {
        var text = AuditText.Current;
        HintText.Text = Loc.F("Audit.Hint", _audit.RetentionDays);
        ItemFilterBanner.Visibility = _item is null ? Visibility.Collapsed : Visibility.Visible;
        if (_item is { } item) ItemFilterText.Text = Loc.F("Audit.ItemFilter", item.Name);

        string query = SearchBox.Text.Trim();
        var rows = new List<AuditRow>();
        for (int i = _audit.Entries.Count - 1; i >= 0; i--) // newest first
        {
            var e = _audit.Entries[i];
            if (_kind is { } kind && e.Kind != kind) continue;
            if (_item is { } it && e.TargetId != it.Id && !e.RelatedIds.Contains(it.Id)) continue;

            string name = text.Name(e);
            string title = text.Title(e);
            string summary = text.Summary(e);
            string heading = name.Length == 0 ? title : $"{title}: {name}";
            string search = string.Join('\n', heading, e.TargetName, summary);
            if (query.Length > 0 && !search.Contains(query, StringComparison.CurrentCultureIgnoreCase)) continue;

            rows.Add(new AuditRow(e, LocalTime(e, "yyyy-MM-dd  HH:mm"), AuditText.Icon(e.Kind), heading, summary));
        }

        var selectedId = (EntryList.SelectedItem as AuditRow)?.Entry.Id;
        EntryList.ItemsSource = rows;
        EntryList.SelectedItem = rows.Find(r => r.Entry.Id == selectedId);
        NothingText.Visibility = rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ShowDetails(EntryList.SelectedItem as AuditRow);
    }

    private static string LocalTime(AuditEntry e, string format) =>
        e.AtUtc.ToLocalTime().ToString(format, CultureInfo.InvariantCulture);

    private void ShowDetails(AuditRow? row)
    {
        PickText.Visibility = row is null ? Visibility.Visible : Visibility.Collapsed;
        DetailsPanel.Visibility = row is null ? Visibility.Collapsed : Visibility.Visible;
        if (row is null) return;

        var text = AuditText.Current;
        DetailsTitle.Text = $"{row.Icon}  {text.Title(row.Entry)}";
        string name = text.Name(row.Entry);
        DetailsName.Text = name;
        DetailsName.Visibility = name.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        DetailsWhen.Text = LocalTime(row.Entry, "yyyy-MM-dd  HH:mm:ss");
        var lines = text.Lines(row.Entry);
        DetailsLines.ItemsSource = lines;
        NoChangesText.Visibility = lines.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void EntryList_SelectionChanged(object sender, SelectionChangedEventArgs e) => ShowDetails(EntryList.SelectedItem as AuditRow);

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => Rebuild();

    private void ClearItemFilter_Click(object sender, RoutedEventArgs e) => ShowItem(null, null);
}
