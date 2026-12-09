using System.IO;
using System.Text.RegularExpressions;
using ClipboardManager.Services;
using Markdig.Extensions.Tables;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace ClipboardManager.Tests;

/// <summary>
/// Keeps docs/user-guide/*.md in step with the app: one guide per language, the same topics in the same order,
/// only the Markdown the Help window can show, and every keyboard shortcut documented.
/// </summary>
public sealed partial class UserGuideTests
{
    private static string GuidePath(string code) => Path.Combine(RepoFiles.Root, "docs", "user-guide", code + ".md");

    private static string Guide(string code) => File.ReadAllText(GuidePath(code)).Replace("\r\n", "\n");

    public static TheoryData<string> Languages => [.. LocalizationService.Languages.Select(l => l.Code)];

    [Theory]
    [MemberData(nameof(Languages))]
    public void Every_language_has_a_guide(string code)
    {
        Assert.True(File.Exists(GuidePath(code)), $"Write docs/user-guide/{code}.md (start from a copy of en.md).");
    }

    [Fact]
    public void English_guide_has_every_help_topic_in_order()
    {
        var expected = Enum.GetValues<HelpTopic>().Select(HelpService.Id);
        Assert.Equal(expected, HelpService.TopicIds(Guide("en")));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Every_guide_has_the_english_topics_in_the_same_order(string code)
    {
        Assert.Equal(HelpService.TopicIds(Guide("en")), HelpService.TopicIds(Guide(code)));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Every_topic_comment_is_followed_by_a_level_2_heading(string code)
    {
        var blocks = MarkdownFlowDocumentBuilder.Parse(Guide(code)).ToList();
        for (int i = 0; i < blocks.Count; i++)
        {
            if (blocks[i] is HtmlBlock html && HelpService.TopicIdOf(html.Lines.ToString()) is { } id)
            {
                Assert.True(i + 1 < blocks.Count && blocks[i + 1] is HeadingBlock { Level: 2 },
                    $"{code}.md: put a '## ' heading right after <!-- topic: {id} -->.");
            }
        }
    }

    /// <summary>The Help window renders a subset of Markdown; anything else would show up as plain text.</summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Guides_use_only_the_supported_markdown(string code)
    {
        var problems = new List<string>();
        foreach (var node in MarkdownFlowDocumentBuilder.Parse(Guide(code)).Descendants())
        {
            string? problem = node switch
            {
                HeadingBlock { Level: > 3 } => "heading deeper than ###",
                HtmlBlock html when HelpService.TopicIdOf(html.Lines.ToString()) is null => "raw HTML: " + html.Lines.ToString().Trim(),
                HtmlInline html => "inline HTML: " + html.Tag,
                LinkInline { IsImage: true } => "image (the in-app guide has no images; put screenshots in the README)",
                LinkInline link when !HelpService.IsWebLink(Uri.TryCreate(link.Url, UriKind.Absolute, out var uri) ? uri : null)
                    => "link that is not http(s): " + link.Url,
                AutolinkInline auto => "bare link, write [text](url) instead: " + auto.Url,
                CodeBlock => "code block",
                HeadingBlock or ParagraphBlock or ListBlock or ListItemBlock or QuoteBlock or ThematicBreakBlock
                    or HtmlBlock or Table or TableRow or TableCell or LiteralInline or EmphasisInline or CodeInline
                    or LinkInline or LineBreakInline => null,
                _ => "unsupported Markdown: " + node.GetType().Name,
            };
            if (problem is not null) problems.Add($"line {node.Line + 1}: {problem}");
        }
        Assert.True(problems.Count == 0, $"{code}.md:\n" + string.Join("\n", problems));
    }

    /// <summary>
    /// Every key that MainWindow handles must be documented, written as `inline code` (shown as a key cap).
    /// A new shortcut makes this test fail until it is added to the map below and to every guide.
    /// </summary>
    [Theory]
    [MemberData(nameof(Languages))]
    public void Every_keyboard_shortcut_is_in_the_guide(string code)
    {
        var shortcutFor = new Dictionary<string, string>
        {
            ["Escape"] = "Esc",
            ["F"] = "Ctrl+F",
            ["N"] = "Ctrl+N",
            ["E"] = "Ctrl+E",
            ["C"] = "Ctrl+Shift+C",
            ["OemPlus"] = "Ctrl+Plus", ["Add"] = "Ctrl+Plus",
            ["OemMinus"] = "Ctrl+Minus", ["Subtract"] = "Ctrl+Minus",
            ["D0"] = "Ctrl+0", ["NumPad0"] = "Ctrl+0",
            ["D1"] = "Ctrl+1", ["NumPad1"] = "Ctrl+1",
            ["D9"] = "Ctrl+9", ["NumPad9"] = "Ctrl+9",
        };
        var keys = KeyName().Matches(RepoFiles.Read("src", "ClipboardManager", "Views", "MainWindow.xaml.cs"))
            .Select(m => m.Groups[1].Value).Distinct().ToList();
        Assert.NotEmpty(keys);

        var unknown = keys.Where(k => !shortcutFor.ContainsKey(k)).ToList();
        Assert.True(unknown.Count == 0,
            "MainWindow handles keys this test doesn't know: " + string.Join(", ", unknown) +
            ". Document the shortcut in every guide and add it to the map in this test.");

        string guide = Guide(code);
        var missing = keys.Select(k => shortcutFor[k]).Append("F1").Distinct()
            .Where(s => !guide.Contains($"`{s}`", StringComparison.Ordinal)).ToList();
        Assert.True(missing.Count == 0, $"{code}.md doesn't mention: " + string.Join(", ", missing));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void The_app_shows_the_same_guide_as_the_repository(string code)
    {
        Assert.Equal(Guide(code), HelpService.LoadGuide(code));
    }

    [Fact]
    public void A_language_without_a_guide_gets_the_english_one()
    {
        Assert.Equal(Guide("en"), HelpService.LoadGuide("xx"));
    }

    [GeneratedRegex(@"\bKey\.(\w+)")]
    private static partial Regex KeyName();
}
