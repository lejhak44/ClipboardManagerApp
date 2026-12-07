using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

/// <summary>
/// Guards that keep translations complete and stop new hard-coded text from slipping in.
/// They read the source files, so they fail in the same build that breaks the rule.
/// </summary>
public partial class LocalizationTests
{
    private static readonly Dictionary<string, string> English = RepoFiles.LoadLanguage(LocalizationService.English);

    public static TheoryData<string> OtherLanguages()
    {
        var data = new TheoryData<string>();
        foreach (var (code, _) in LocalizationService.Languages.Where(l => l.Code != LocalizationService.English))
            data.Add(code);
        return data;
    }

    [Fact]
    public void Every_offered_language_has_a_file_named_after_its_code_with_its_native_name()
    {
        foreach (var (code, nativeName) in LocalizationService.Languages)
        {
            Assert.True(File.Exists(Path.Combine(RepoFiles.LocalizationDir, code + ".xaml")), $"Localization/{code}.xaml is missing");
            Assert.Equal(nativeName, RepoFiles.LoadLanguage(code)["Language.NativeName"]);
        }
    }

    [Theory]
    [MemberData(nameof(OtherLanguages))]
    public void Every_language_has_exactly_the_english_keys(string code)
    {
        var translated = RepoFiles.LoadLanguage(code);

        Assert.Empty(English.Keys.Except(translated.Keys));   // missing translations
        Assert.Empty(translated.Keys.Except(English.Keys));   // keys English doesn't have (typos, leftovers)
    }

    [Fact]
    public void No_text_is_empty()
    {
        foreach (var (code, _) in LocalizationService.Languages)
        {
            var empty = RepoFiles.LoadLanguage(code).Where(kv => string.IsNullOrWhiteSpace(kv.Value)).Select(kv => kv.Key);
            Assert.True(!empty.Any(), $"{code}.xaml has empty texts: {string.Join(", ", empty)}");
        }
    }

    [Theory]
    [MemberData(nameof(OtherLanguages))]
    public void Translations_keep_the_english_placeholders(string code)
    {
        foreach (var (key, value) in RepoFiles.LoadLanguage(code))
        {
            if (!English.TryGetValue(key, out var english)) continue;
            Assert.True(Placeholders(english).SetEquals(Placeholders(value)),
                $"{code}.xaml '{key}' must use the same placeholders as English ({string.Join(" ", Placeholders(english))})");
        }
    }

    [Fact]
    public void Every_key_the_app_uses_exists_in_english()
    {
        var used = new SortedSet<string>();

        foreach (var file in Directory.EnumerateFiles(RepoFiles.AppDir, "*.xaml", SearchOption.AllDirectories).Where(IsSource))
        {
            if (file.StartsWith(RepoFiles.LocalizationDir, StringComparison.OrdinalIgnoreCase)) continue;
            foreach (Match m in DynamicResourceKey().Matches(File.ReadAllText(file)))
                used.Add(m.Groups[1].Value);
        }
        // Text keys look like "Area.Element" in code: Loc.T("Toast.Saved"), SetResourceReference(..., "App.Name"), level keys, ...
        foreach (var file in Directory.EnumerateFiles(RepoFiles.AppDir, "*.cs", SearchOption.AllDirectories).Where(IsSource))
        {
            // Skip comment lines, e.g. <see cref="VaultService.TryUnlock"/> in doc comments.
            var code = File.ReadLines(file).Where(line => !line.TrimStart().StartsWith("//"));
            foreach (Match m in KeyLiteral().Matches(string.Join('\n', code)))
                used.Add(m.Groups[1].Value);
        }

        Assert.NotEmpty(used);
        var missing = used.Where(k => !English.ContainsKey(k)).ToList();
        Assert.True(missing.Count == 0, "Keys used by the app but missing from en.xaml: " + string.Join(", ", missing));
    }

    [Fact]
    public void Views_have_no_hard_coded_text()
    {
        var problems = new List<string>();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(RepoFiles.AppDir, "Views"), "*.xaml"))
        {
            string name = Path.GetFileName(file);
            foreach (Match m in TextAttribute().Matches(File.ReadAllText(file)))
            {
                string value = m.Groups[2].Value;
                if (!value.StartsWith('{') && value.Any(char.IsLetter))
                    problems.Add($"{name}: {m.Groups[1].Value}=\"{value}\"");
            }
            foreach (var text in XDocument.Load(file).DescendantNodes().OfType<XText>())
            {
                if (text.Value.Any(char.IsLetter))
                    problems.Add($"{name}: inline text \"{text.Value.Trim()}\"");
            }
        }
        Assert.True(problems.Count == 0,
            "Put these texts in Localization/en.xaml (and the other languages) and use {DynamicResource Key}:\n" + string.Join("\n", problems));
    }

    [Theory]
    [InlineData(null, "fil-PH", "fil")]
    [InlineData(null, "tl-PH", "fil")]
    [InlineData(null, "fil", "fil")]
    [InlineData(null, "en-GB", "en")]
    [InlineData(null, "en-US", "en")]
    [InlineData(null, "ja-JP", "en")]
    [InlineData("en", "fil-PH", "en")]
    [InlineData("fil", "ja-JP", "fil")]
    [InlineData("FIL", "en-US", "fil")]
    [InlineData("de", "fil-PH", "fil")]   // a language the app doesn't offer counts as Automatic
    [InlineData("de", "en-US", "en")]
    [InlineData("", "en-US", "en")]
    public void Resolve_picks_the_language_to_use(string? preference, string windowsLanguage, string expected)
    {
        Assert.Equal(expected, LocalizationService.Resolve(preference, CultureInfo.GetCultureInfo(windowsLanguage)));
    }

    [Fact]
    public void Loc_without_a_running_app_returns_the_key()
    {
        Assert.Equal("Toast.Saved", Loc.T("Toast.Saved"));
        Assert.Equal("1 of 2", Loc.F("{0} of {1}", 1, 2));
    }

    private static bool IsSource(string path) =>
        !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") &&
        !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}");

    private static HashSet<string> Placeholders(string text) =>
        Placeholder().Matches(text).Select(m => m.Value).ToHashSet();

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex Placeholder();

    // Text keys contain a dot; brush and style keys don't.
    [GeneratedRegex(@"\{DynamicResource\s+([A-Za-z]+(?:\.[A-Za-z]+)+)\s*\}")]
    private static partial Regex DynamicResourceKey();

    [GeneratedRegex(@"""([A-Z][A-Za-z0-9]*(?:\.[A-Z][A-Za-z0-9]*)+)""")]
    private static partial Regex KeyLiteral();

    [GeneratedRegex(@"\s(Text|Content|ToolTip|Title|Header)=""([^""]*)""")]
    private static partial Regex TextAttribute();
}
