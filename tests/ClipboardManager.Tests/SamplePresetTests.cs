using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public class SamplePresetTests
{
    [Fact]
    public void New_vault_has_two_sample_presets_with_the_given_names()
    {
        var data = VaultData.CreateDefault("Work account", "Personal account");

        Assert.Equal(new[] { "Work account", "Personal account" }, data.Presets.Select(p => p.Name));
        Assert.Equal("#DC2626", data.Presets[0].Color); // work account: red
        Assert.Equal("#2563EB", data.Presets[1].Color); // personal account: blue

        foreach (var preset in data.Presets)
        {
            Assert.Collection(preset.Fields,
                f => { Assert.Equal("Email", f.Label); Assert.Equal("", f.Value); Assert.False(f.IsSecret); },
                f => { Assert.Equal("Password", f.Label); Assert.Equal("", f.Value); Assert.True(f.IsSecret); });
        }
    }

    [Fact]
    public void Sample_presets_have_distinct_ids()
    {
        var data = VaultData.CreateDefault("A", "B");
        Assert.Equal(data.Presets.Count, data.Presets.Select(p => p.Id).Distinct().Count());
    }

    [Fact]
    public void Sample_names_are_generic_in_english()
    {
        var texts = RepoFiles.LoadLanguage(LocalizationService.English);

        Assert.Equal("Work account", texts["Sample.WorkAccount"]);
        Assert.Equal("Personal account", texts["Sample.PersonalAccount"]);
    }

    [Fact]
    public void Sample_names_are_set_and_distinct_in_every_language()
    {
        foreach (var (code, _) in LocalizationService.Languages)
        {
            var texts = RepoFiles.LoadLanguage(code);
            string work = texts["Sample.WorkAccount"], personal = texts["Sample.PersonalAccount"];

            Assert.False(string.IsNullOrWhiteSpace(work), $"{code}: Sample.WorkAccount is empty");
            Assert.False(string.IsNullOrWhiteSpace(personal), $"{code}: Sample.PersonalAccount is empty");
            Assert.NotEqual(work, personal);
        }
    }
}
