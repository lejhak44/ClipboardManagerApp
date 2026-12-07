using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public sealed class MarkdownFlowDocumentBuilderTests
{
    private const string Sample = """
        # Guide title

        Intro with **bold**, *italic*, `Ctrl+1` and a [link](https://example.com/page).

        <!-- topic: first -->
        ## First topic

        - one
          - nested
        - two

        1. step one
        2. step two

        > **Tip:** quoted text

        | Keys | Action |
        | --- | --- |
        | `Ctrl+F` | Search |

        ---

        <!-- a normal comment -->

        <!-- topic: second -->
        ## Second *topic*

        Last paragraph.
        """;

    [Fact]
    public void Builds_the_expected_blocks() => Sta.Run(() =>
    {
        var blocks = MarkdownFlowDocumentBuilder.Build(Sample).Document.Blocks.ToList();

        Assert.Collection(blocks,
            b => AssertHeading(b, "Guide title", 24),
            b => Assert.IsType<Paragraph>(b),
            b => AssertHeading(b, "First topic", 20),
            b => Assert.Equal(TextMarkerStyle.Disc, Assert.IsType<List>(b).MarkerStyle),
            b => Assert.Equal(TextMarkerStyle.Decimal, Assert.IsType<List>(b).MarkerStyle),
            b => Assert.Equal("Tip: quoted text", Text(Assert.IsType<Section>(b))),
            b => Assert.IsType<Table>(b),
            b => Assert.IsType<Paragraph>(b),                 // the rule
            b => AssertHeading(b, "Second topic", 20),
            b => Assert.Equal("Last paragraph.", Text(b)));
    });

    [Fact]
    public void Formats_inline_text() => Sta.Run(() =>
    {
        var intro = (Paragraph)MarkdownFlowDocumentBuilder.Build(Sample).Document.Blocks.ElementAt(1);
        var inlines = intro.Inlines.ToList();

        Assert.Equal("Intro with bold, italic, Ctrl+1 and a link.", Text(intro));
        Assert.Contains(inlines, i => i is Bold && Text(i) == "bold");
        Assert.Contains(inlines, i => i is Italic && Text(i) == "italic");
        var key = Assert.Single(inlines.OfType<Run>(), r => r.Text == "Ctrl+1");
        Assert.Contains("Consolas", key.FontFamily.Source);
        var link = Assert.Single(inlines.OfType<Hyperlink>());
        Assert.Equal(new Uri("https://example.com/page"), link.NavigateUri);
        Assert.Equal("link", Text(link));
    });

    [Fact]
    public void Builds_nested_lists_and_tables() => Sta.Run(() =>
    {
        var blocks = MarkdownFlowDocumentBuilder.Build(Sample).Document.Blocks.ToList();

        var bullets = (List)blocks[3];
        Assert.Equal(2, bullets.ListItems.Count);
        var nested = Assert.Single(bullets.ListItems.FirstListItem!.Blocks.OfType<List>());
        var nestedText = (Paragraph)nested.ListItems.FirstListItem!.Blocks.FirstBlock!;
        Assert.Equal("nested", string.Concat(nestedText.Inlines.OfType<Run>().Select(r => r.Text)));   // TextRange would add the bullet

        var table = (Table)blocks[6];
        Assert.Equal(2, table.Columns.Count);
        var rows = table.RowGroups.Single().Rows;
        Assert.Equal(2, rows.Count);
        Assert.Equal(FontWeights.SemiBold, rows[0].FontWeight);                 // header row
        Assert.Equal(["Ctrl+F", "Search"], rows[1].Cells.Select(c => Text(c.Blocks.FirstBlock!)));
    });

    [Fact]
    public void Finds_topics_and_hides_comments() => Sta.Run(() =>
    {
        var guide = MarkdownFlowDocumentBuilder.Build(Sample);

        Assert.Equal(["first", "second"], guide.Topics.Select(t => t.Id));
        Assert.Equal(["First topic", "Second topic"], guide.Topics.Select(t => t.Title));
        Assert.Same(guide.Document.Blocks.ElementAt(2), guide.Find("first")!.Anchor);
        Assert.Null(guide.Find("missing"));

        string all = new TextRange(guide.Document.ContentStart, guide.Document.ContentEnd).Text;
        Assert.DoesNotContain("<!--", all);
        Assert.DoesNotContain("topic:", all);
    });

    [Fact]
    public void Renders_every_guide_with_all_its_topics() => Sta.Run(() =>
    {
        foreach (var (code, _) in LocalizationService.Languages)
        {
            var guide = MarkdownFlowDocumentBuilder.Build(HelpService.LoadGuide(code));
            Assert.Equal(Enum.GetValues<HelpTopic>().Select(HelpService.Id), guide.Topics.Select(t => t.Id));
            Assert.All(guide.Topics, t => Assert.False(string.IsNullOrWhiteSpace(t.Title)));
        }
    });

    private static void AssertHeading(Block block, string text, double size)
    {
        var p = Assert.IsType<Paragraph>(block);
        Assert.Equal(text, Text(p));
        Assert.Equal(FontWeights.Bold, p.FontWeight);
        Assert.Equal(size, p.FontSize);
    }

    private static string Text(TextElement element) =>
        new TextRange(element.ContentStart, element.ContentEnd).Text.Trim();
}
