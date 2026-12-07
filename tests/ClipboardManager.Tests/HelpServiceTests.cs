using System.Xml.Linq;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public sealed class HelpServiceTests
{
    [Theory]
    [InlineData("https://github.com/someone/project", true)]
    [InlineData("http://example.com", true)]
    [InlineData("file:///C:/Windows/System32/calc.exe", false)]
    [InlineData("mailto:someone@example.com", false)]
    [InlineData("ms-settings:privacy", false)]
    public void Only_web_links_are_opened(string link, bool opens)
    {
        Assert.Equal(opens, HelpService.IsWebLink(new Uri(link)));
    }

    [Fact]
    public void Relative_or_missing_links_are_not_opened()
    {
        Assert.False(HelpService.IsWebLink(new Uri("#settings", UriKind.Relative)));
        Assert.False(HelpService.IsWebLink(null));
        Assert.False(HelpService.OpenWebLink(new Uri("file:///C:/Windows")));
    }

    [Theory]
    [InlineData("<!-- topic: getting-started -->", "getting-started")]
    [InlineData("<!--topic:security-->\n", "security")]
    [InlineData("<!-- just a comment -->", null)]
    [InlineData("<!-- topic: a --> trailing text", null)]
    public void Recognizes_topic_comments(string html, string? id)
    {
        Assert.Equal(id, HelpService.TopicIdOf(html));
    }

    [Fact]
    public void Third_party_notices_are_embedded_without_their_title()
    {
        string notices = HelpService.LoadThirdPartyNotices();

        Assert.Contains("## Markdig", notices);
        Assert.False(notices.StartsWith("# ", StringComparison.Ordinal));
    }

    /// <summary>Every NuGet package the app ships must be listed, with the same version, in THIRD-PARTY-NOTICES.md.</summary>
    [Fact]
    public void Third_party_notices_list_every_package_the_app_uses()
    {
        var csproj = XDocument.Load(System.IO.Path.Combine(RepoFiles.AppDir, "ClipboardManager.csproj"));
        string notices = RepoFiles.Read("THIRD-PARTY-NOTICES.md");

        var packages = csproj.Descendants("PackageReference").ToList();
        Assert.NotEmpty(packages);
        foreach (var package in packages)
        {
            string name = package.Attribute("Include")!.Value;
            string version = package.Attribute("Version")!.Value;
            Assert.Contains($"## {name}", notices);
            Assert.Contains($"Version: {version}", notices);
        }
    }

    [Fact]
    public void Version_matches_Directory_Build_props()
    {
        var props = XDocument.Load(System.IO.Path.Combine(RepoFiles.Root, "Directory.Build.props"));
        string version = props.Descendants("Version").Single().Value;

        Assert.Equal(version, AppInfo.Version);
    }

    [Theory]
    [InlineData("1.0.0+3f2a9c1", "1.0.0")]
    [InlineData("1.2.3-beta.1", "1.2.3-beta.1")]
    [InlineData("", "0.0.0")]
    [InlineData(null, "0.0.0")]
    public void Version_drops_build_metadata(string? informational, string expected)
    {
        Assert.Equal(expected, AppInfo.CleanVersion(informational));
    }

    [Theory]
    [InlineData("https://github.com/someone/ClipboardManagerApp", true)]
    [InlineData("https://github.com/YOUR-USERNAME/ClipboardManagerApp", false)]
    [InlineData("http://github.com/someone/ClipboardManagerApp", false)]
    [InlineData("", false)]
    public void Website_link_is_hidden_while_the_url_is_a_placeholder(string url, bool shown)
    {
        Assert.Equal(shown, AppInfo.IsRealUrl(url));
    }

    [Fact]
    public void Repository_url_comes_from_the_build()
    {
        Assert.EndsWith("/ClipboardManagerApp", AppInfo.RepositoryUrl);
    }
}
