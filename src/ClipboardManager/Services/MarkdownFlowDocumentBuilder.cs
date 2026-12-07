using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Markdig;
using Md = Markdig.Syntax;
using MdInlines = Markdig.Syntax.Inlines;
using MdTables = Markdig.Extensions.Tables;

namespace ClipboardManager.Services;

/// <summary>A topic of a guide: its id from the topic comment, its heading text, and the heading to scroll to.</summary>
public sealed record GuideTopic(string Id, string Title, Block Anchor);

/// <summary>A rendered guide and its topics, in document order.</summary>
public sealed record GuideDocument(FlowDocument Document, IReadOnlyList<GuideTopic> Topics)
{
    public GuideTopic? Find(string id) => Topics.FirstOrDefault(t => t.Id == id);
}

/// <summary>
/// Turns the user guide's Markdown into a WPF <see cref="FlowDocument"/>. It supports the subset the guide uses
/// (headings 1-3, paragraphs, nested lists, bold and italic, inline code as key caps, links, quotes, pipe tables,
/// rules, and &lt;!-- topic: id --&gt; markers). Anything else is shown as plain text. Colors are theme resources,
/// so an open document repaints when the theme changes. Must run on a UI (STA) thread.
/// </summary>
public static class MarkdownFlowDocumentBuilder
{
    private static readonly MarkdownPipeline s_pipeline = new MarkdownPipelineBuilder().UsePipeTables().Build();
    private static readonly FontFamily s_textFont = new("Segoe UI");
    private static readonly FontFamily s_codeFont = new("Cascadia Mono, Consolas");

    public static Md.MarkdownDocument Parse(string markdown) => Markdown.Parse(markdown, s_pipeline);

    /// <summary>An empty document with the app's text style.</summary>
    public static FlowDocument CreateDocument()
    {
        var doc = new FlowDocument
        {
            FontFamily = s_textFont,
            FontSize = 14,
            PagePadding = new Thickness(28, 22, 28, 28),
            TextAlignment = TextAlignment.Left,
            MaxPageWidth = 860,
        };
        doc.SetResourceReference(FlowDocument.ForegroundProperty, "TextBrush");
        return doc;
    }

    public static GuideDocument Build(string markdown)
    {
        var doc = CreateDocument();
        var topics = Append(doc.Blocks, markdown);
        return new GuideDocument(doc, topics);
    }

    /// <summary>Adds the rendered Markdown to <paramref name="target"/> and returns the topics it found.</summary>
    public static IReadOnlyList<GuideTopic> Append(BlockCollection target, string markdown)
    {
        var topics = new List<GuideTopic>();
        string? pendingTopic = null;
        foreach (var block in Parse(markdown))
        {
            if (block is Md.HtmlBlock html && HelpService.TopicIdOf(html.Lines.ToString()) is { } id)
            {
                pendingTopic = id;
                continue;
            }
            if (BuildBlock(block, inList: false) is not { } built) continue;

            target.Add(built);
            if (pendingTopic is not null)
            {
                string title = block is Md.HeadingBlock heading ? PlainText(heading.Inline) : "";
                topics.Add(new GuideTopic(pendingTopic, title, built));
                pendingTopic = null;
            }
        }
        return topics;
    }

    // ---------- Blocks ----------

    private static Block? BuildBlock(Md.Block block, bool inList) => block switch
    {
        Md.HeadingBlock heading => BuildHeading(heading),
        Md.ParagraphBlock paragraph => BuildParagraph(paragraph.Inline, inList),
        Md.ListBlock list => BuildList(list),
        Md.QuoteBlock quote => BuildQuote(quote),
        MdTables.Table table => BuildTable(table),
        Md.ThematicBreakBlock => BuildRule(),
        Md.HtmlBlock html => html.Lines.ToString().TrimStart().StartsWith("<!--", StringComparison.Ordinal)
            ? null                                     // other comments stay invisible, as on GitHub
            : PlainParagraph(html.Lines.ToString()),
        Md.LeafBlock leaf => leaf.Inline is { } inline ? BuildParagraph(inline, inList) : PlainParagraph(leaf.Lines.ToString()),
        Md.ContainerBlock container => BuildContainer(container, inList),
        _ => null,
    };

    private static Paragraph BuildHeading(Md.HeadingBlock heading)
    {
        int level = Math.Clamp(heading.Level, 1, 3);
        var p = new Paragraph
        {
            FontWeight = FontWeights.Bold,
            FontSize = level switch { 1 => 24, 2 => 20, _ => 16 },
            Margin = level switch
            {
                1 => new Thickness(0, 0, 0, 12),
                2 => new Thickness(0, 26, 0, 10),
                _ => new Thickness(0, 16, 0, 6),
            },
        };
        if (level == 2)
        {
            p.Padding = new Thickness(0, 0, 0, 6);
            p.BorderThickness = new Thickness(0, 0, 0, 1);
            p.SetResourceReference(Block.BorderBrushProperty, "LineBrush");
        }
        AddInlines(p.Inlines, heading.Inline);
        return p;
    }

    private static Paragraph BuildParagraph(MdInlines.ContainerInline? inline, bool inList)
    {
        var p = new Paragraph { Margin = new Thickness(0, 0, 0, inList ? 4 : 10) };
        AddInlines(p.Inlines, inline);
        return p;
    }

    private static Paragraph PlainParagraph(string text) =>
        new(new Run(text.TrimEnd())) { Margin = new Thickness(0, 0, 0, 10), FontFamily = s_codeFont };

    private static List BuildList(Md.ListBlock source)
    {
        var list = new List
        {
            MarkerStyle = source.IsOrdered ? TextMarkerStyle.Decimal : TextMarkerStyle.Disc,
            Margin = new Thickness(0, 0, 0, 10),
            Padding = new Thickness(22, 0, 0, 0),
        };
        if (source.IsOrdered && int.TryParse(source.OrderedStart, out int start)) list.StartIndex = start;

        foreach (var child in source)
        {
            var item = new ListItem();
            if (child is Md.ListItemBlock itemBlock)
            {
                foreach (var block in itemBlock)
                {
                    if (BuildBlock(block, inList: true) is { } built) item.Blocks.Add(built);
                }
            }
            list.ListItems.Add(item);
        }
        return list;
    }

    private static Section BuildQuote(Md.QuoteBlock quote)
    {
        var section = new Section
        {
            Padding = new Thickness(14, 10, 14, 4),
            Margin = new Thickness(0, 4, 0, 14),
            BorderThickness = new Thickness(3, 0, 0, 0),
        };
        section.SetResourceReference(Block.BorderBrushProperty, "AccentBrush");
        section.SetResourceReference(TextElement.BackgroundProperty, "AccentSoftBrush");
        foreach (var block in quote)
        {
            if (BuildBlock(block, inList: false) is { } built) section.Blocks.Add(built);
        }
        return section;
    }

    private static Section BuildContainer(Md.ContainerBlock container, bool inList)
    {
        var section = new Section();
        foreach (var block in container)
        {
            if (BuildBlock(block, inList) is { } built) section.Blocks.Add(built);
        }
        return section;
    }

    private static Table BuildTable(MdTables.Table source)
    {
        var table = new Table { CellSpacing = 0, Margin = new Thickness(0, 4, 0, 14), BorderThickness = new Thickness(1) };
        table.SetResourceReference(Block.BorderBrushProperty, "LineBrush");

        int columns = source.OfType<MdTables.TableRow>().Select(r => r.Count).DefaultIfEmpty(0).Max();
        // FlowDocument tables can't size Auto columns, so use proportions: the last column (usually the
        // description) gets twice the room of the others.
        for (int i = 0; i < columns; i++)
            table.Columns.Add(new TableColumn { Width = new GridLength(i == columns - 1 && columns > 1 ? 2 : 1, GridUnitType.Star) });

        var group = new TableRowGroup();
        table.RowGroups.Add(group);
        foreach (var row in source.OfType<MdTables.TableRow>())
        {
            var tableRow = new TableRow();
            if (row.IsHeader)
            {
                tableRow.FontWeight = FontWeights.SemiBold;
                tableRow.SetResourceReference(TextElement.BackgroundProperty, "SubtleBrush");
            }
            foreach (var cell in row.OfType<MdTables.TableCell>())
            {
                var tableCell = new TableCell { Padding = new Thickness(10, 6, 10, 6), BorderThickness = new Thickness(0, 0, 0, 1) };
                tableCell.SetResourceReference(TableCell.BorderBrushProperty, "LineBrush");
                foreach (var block in cell)
                {
                    if (BuildBlock(block, inList: true) is { } built)
                    {
                        built.Margin = new Thickness(0);
                        tableCell.Blocks.Add(built);
                    }
                }
                tableRow.Cells.Add(tableCell);
            }
            group.Rows.Add(tableRow);
        }
        return table;
    }

    private static Paragraph BuildRule()
    {
        var p = new Paragraph { FontSize = 2, Margin = new Thickness(0, 10, 0, 18), BorderThickness = new Thickness(0, 0, 0, 1) };
        p.SetResourceReference(Block.BorderBrushProperty, "LineBrush");
        return p;
    }

    // ---------- Inlines ----------

    private static void AddInlines(InlineCollection target, MdInlines.ContainerInline? container)
    {
        if (container is null) return;
        foreach (var inline in container)
        {
            if (BuildInline(inline) is { } built) target.Add(built);
        }
    }

    private static Inline? BuildInline(MdInlines.Inline inline)
    {
        switch (inline)
        {
            case MdInlines.LiteralInline literal:
                return new Run(literal.Content.ToString());

            case MdInlines.EmphasisInline emphasis:
                // **bold** has two delimiters, *italic* one; ***both*** arrives as nested emphasis.
                Span span = emphasis.DelimiterCount >= 2 ? new Bold() : new Italic();
                AddInlines(span.Inlines, emphasis);
                return span;

            case MdInlines.CodeInline code:
                // Shortcuts are written as inline code (`Ctrl+1`) and shown as key caps.
                var key = new Run(code.Content) { FontFamily = s_codeFont, FontWeight = FontWeights.SemiBold };
                key.SetResourceReference(TextElement.BackgroundProperty, "SubtleBrush");
                return key;

            case MdInlines.LinkInline { IsImage: true } image:
                // Images are not part of the in-app guide; show their alt text.
                var alt = new Span();
                AddInlines(alt.Inlines, image);
                return alt;

            case MdInlines.LinkInline link:
                return BuildLink(link.Url, link);

            case MdInlines.AutolinkInline auto:
                return BuildLink(auto.IsEmail ? null : auto.Url, null, auto.Url);

            case MdInlines.LineBreakInline lineBreak:
                return lineBreak.IsHard ? new LineBreak() : new Run(" ");

            case MdInlines.HtmlInline html:
                return new Run(html.Tag);

            case MdInlines.ContainerInline container:
                var group = new Span();
                AddInlines(group.Inlines, container);
                return group;

            default:
                return new Run(inline.ToString());
        }
    }

    private static Hyperlink BuildLink(string? url, MdInlines.ContainerInline? content, string? text = null)
    {
        var link = new Hyperlink();
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri)) link.NavigateUri = uri;
        if (url is not null) link.ToolTip = url;
        link.SetResourceReference(TextElement.ForegroundProperty, "AccentBrush");
        if (content is not null) AddInlines(link.Inlines, content);
        else link.Inlines.Add(new Run(text ?? url ?? ""));
        return link;
    }

    /// <summary>The text of some inlines without formatting, e.g. a heading's title for the table of contents.</summary>
    public static string PlainText(MdInlines.ContainerInline? container)
    {
        var text = new System.Text.StringBuilder();
        AppendPlainText(text, container);
        return text.ToString().Trim();
    }

    private static void AppendPlainText(System.Text.StringBuilder text, MdInlines.ContainerInline? container)
    {
        if (container is null) return;
        foreach (var inline in container)
        {
            switch (inline)
            {
                case MdInlines.LiteralInline literal: text.Append(literal.Content.ToString()); break;
                case MdInlines.CodeInline code: text.Append(code.Content); break;
                case MdInlines.LineBreakInline: text.Append(' '); break;
                case MdInlines.ContainerInline inner: AppendPlainText(text, inner); break;
            }
        }
    }
}
