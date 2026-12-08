using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
using System.Windows.Threading;
using ClipboardManager.Services;

namespace ClipboardManager.Views;

/// <summary>
/// The user guide (docs/user-guide/&lt;language&gt;.md, embedded in the app) with a table of contents, plus an About page.
/// Modeless and ownerless: it can sit beside the main window, stays open when the main window hides to the tray,
/// and works before the vault is unlocked. App.ShowHelp keeps it to a single instance.
/// </summary>
public partial class HelpWindow : Window
{
    public const string AboutId = "about";

    /// <summary>One entry of the table of contents.</summary>
    public sealed record TocEntry(string Id, string Title);

    private GuideDocument _guide = null!;
    private FlowDocument _about = null!;
    private List<TocEntry> _toc = [];
    private string _currentId = HelpService.Id(HelpTopic.GettingStarted);
    private ScrollViewer? _scroller;
    private bool _selectingInCode;       // the table of contents is being updated by code, not by the user
    private double? _scrollingTo;        // offset of a scroll started by code, so it isn't mistaken for the user's

    public HelpWindow()
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        AddHandler(Hyperlink.RequestNavigateEvent, new RequestNavigateEventHandler(OnRequestNavigate));
        Load();

        Loaded += (_, _) =>
        {
            _scroller = FindScroller(Viewer);
            if (_scroller is not null) _scroller.ScrollChanged += OnScrollChanged;
            ShowTopic(_currentId);
        };
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && Keyboard.Modifiers == ModifierKeys.None)
            {
                Close();
                e.Handled = true;
            }
        };
        LocalizationService.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) => LocalizationService.LanguageChanged -= OnLanguageChanged;
    }

    /// <summary>The topic being read, or <see cref="AboutId"/>.</summary>
    public string CurrentTopicId => _currentId;

    public void ShowTopic(HelpTopic topic) => ShowTopic(HelpService.Id(topic));

    /// <summary>Selects the topic in the table of contents and scrolls the guide to it (or shows About).</summary>
    public void ShowTopic(string id)
    {
        _currentId = id;
        SelectInToc(id);

        if (id == AboutId)
        {
            Viewer.Document = _about;
            _scroller?.ScrollToTop();
            return;
        }

        if (!ReferenceEquals(Viewer.Document, _guide.Document)) Viewer.Document = _guide.Document;
        if ((_guide.Find(id) ?? _guide.Topics.FirstOrDefault()) is not { } topic) return;
        // Wait for layout, so the heading has a position to scroll to.
        Dispatcher.InvokeAsync(() => ScrollTo(topic.Anchor), DispatcherPriority.Loaded);
    }

    private void Load()
    {
        _guide = MarkdownFlowDocumentBuilder.Build(HelpService.LoadGuide(LocalizationService.Current));
        _about = BuildAbout();
        _toc = [.. _guide.Topics.Select(t => new TocEntry(t.Id, t.Title)), new TocEntry(AboutId, Loc.T("Help.About"))];

        _selectingInCode = true;
        TopicList.ItemsSource = _toc;
        _selectingInCode = false;
    }

    /// <summary>The guide follows the language; the reader stays on the same topic.</summary>
    private void OnLanguageChanged()
    {
        string id = _currentId;
        Load();
        ShowTopic(id);
    }

    // ---------- Navigation ----------

    private void TopicList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_selectingInCode && TopicList.SelectedItem is TocEntry entry) ShowTopic(entry.Id);
    }

    private void SelectInToc(string id)
    {
        _selectingInCode = true;
        TopicList.SelectedItem = _toc.FirstOrDefault(t => t.Id == id);
        if (TopicList.SelectedItem is not null) TopicList.ScrollIntoView(TopicList.SelectedItem);
        _selectingInCode = false;
    }

    /// <summary>Scrolls so the heading sits at the top of the view (or as high as the guide's length allows).</summary>
    private void ScrollTo(Block anchor)
    {
        if (_scroller is null)
        {
            anchor.BringIntoView();
            return;
        }
        Rect heading = anchor.ContentStart.GetCharacterRect(LogicalDirection.Forward);
        if (heading.IsEmpty)
        {
            anchor.BringIntoView();
            return;
        }
        // The rectangle is relative to the visible part of the document.
        double target = Math.Clamp(_scroller.VerticalOffset + heading.Top - 12, 0, _scroller.ScrollableHeight);
        _scrollingTo = target;
        _scroller.ScrollToVerticalOffset(target);
    }

    /// <summary>When the user scrolls, the table of contents follows the topic being read.</summary>
    private void OnScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.VerticalChange == 0 || _scroller is null || !ReferenceEquals(Viewer.Document, _guide.Document)) return;
        if (_scrollingTo is { } target)
        {
            _scrollingTo = null;
            if (Math.Abs(e.VerticalOffset - target) < 1) return;   // our own jump to a topic
        }

        // The topic being read is the last one whose heading is in the upper third of the view, or above it.
        string? reading = null;
        foreach (var topic in _guide.Topics)
        {
            Rect heading = topic.Anchor.ContentStart.GetCharacterRect(LogicalDirection.Forward);
            if (heading.IsEmpty || heading.Top > _scroller.ViewportHeight / 3) break;
            reading = topic.Id;
        }
        reading ??= _guide.Topics.FirstOrDefault()?.Id;
        if (reading is not null && reading != _currentId)
        {
            _currentId = reading;
            SelectInToc(reading);
        }
    }

    private static ScrollViewer? FindScroller(DependencyObject root)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is ScrollViewer scroller) return scroller;
            if (FindScroller(child) is { } found) return found;
        }
        return null;
    }

    // ---------- Links and About ----------

    /// <summary>Web links open in the default browser. Any other kind of link is ignored.</summary>
    private void OnRequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        e.Handled = true;
        try
        {
            HelpService.OpenWebLink(e.Uri);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, Loc.F("Help.Error.OpenLink", ex.Message), Loc.T("App.Name"),
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private FlowDocument BuildAbout()
    {
        string about =
            $"# {Loc.T("App.Name")}\n\n" +
            $"**{Loc.F("Help.About.Version", AppInfo.Version)}**\n\n" +
            $"{Loc.T("Help.About.Description")}\n\n" +
            $"{Loc.T("Help.About.License")}\n\n" +
            (AppInfo.HasRepositoryUrl ? $"[{Loc.T("Help.About.Website")}]({AppInfo.RepositoryUrl})\n\n" : "") +
            $"## {Loc.T("Help.About.DataFolder")}\n\n" +
            $"`{AppPaths.DataDir}`\n\n" +
            $"{Loc.T("Help.About.DataFolder.Hint")}\n";

        var doc = MarkdownFlowDocumentBuilder.CreateDocument();
        MarkdownFlowDocumentBuilder.Append(doc.Blocks, about);

        var openFolder = new Button
        {
            Content = Loc.T("Help.About.OpenFolder"),
            Style = (Style)FindResource("SecondaryButton"),
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        openFolder.Click += (_, _) =>
        {
            try
            {
                HelpService.OpenDataFolder();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.F("Help.Error.OpenFolder", ex.Message), Loc.T("App.Name"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };
        doc.Blocks.Add(new BlockUIContainer(openFolder) { Margin = new Thickness(0, 0, 0, 10) });

        // The notices' own sections go one level below "Open-source components".
        MarkdownFlowDocumentBuilder.Append(doc.Blocks,
            $"## {Loc.T("Help.About.Licenses")}\n\n" + HelpService.LoadThirdPartyNotices().Replace("\n## ", "\n### "));
        return doc;
    }
}
