using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public class CopyAllFormatterTests
{
    private static Preset P(string name, params CredentialField[] fields) => new() { Name = name, Fields = fields.ToList() };
    private static CredentialField F(string label, string value) => new(label, value, isSecret: false);
    private static CredentialField Secret(string label, string value) => new(label, value, isSecret: true);

    [Fact]
    public void A_preset_is_its_name_then_label_and_value_pairs_separated_by_blank_lines()
    {
        var result = CopyAllFormatter.FormatPreset(P("Test Machine", F("Address", "192.0.2.10"), F("Port", "3389")));

        Assert.Equal("Test Machine\r\n\r\nAddress\r\n192.0.2.10\r\n\r\nPort\r\n3389", result.Text);
        Assert.Equal(1, result.PresetCount);
        Assert.False(result.SkippedSecret);
    }

    [Fact]
    public void A_single_field_has_no_trailing_line_break()
    {
        var result = CopyAllFormatter.FormatPreset(P("Router", F("Address", "192.0.2.1")));

        Assert.Equal("Router\r\n\r\nAddress\r\n192.0.2.1", result.Text);
    }

    [Fact]
    public void Fields_keep_the_preset_order()
    {
        var result = CopyAllFormatter.FormatPreset(P("X", F("Zeta", "1"), F("Alpha", "2")));

        Assert.Equal("X\r\n\r\nZeta\r\n1\r\n\r\nAlpha\r\n2", result.Text);
    }

    [Fact]
    public void A_value_with_line_breaks_is_copied_unchanged()
    {
        var result = CopyAllFormatter.FormatPreset(P("Notes", F("Steps", "one\r\ntwo\nthree")));

        Assert.Equal("Notes\r\n\r\nSteps\r\none\r\ntwo\nthree", result.Text);
    }

    [Fact]
    public void Presets_are_separated_by_a_divider_line_in_the_given_order()
    {
        var result = CopyAllFormatter.FormatPresets([P("A", F("User", "a")), P("B", F("User", "b"))]);

        Assert.Equal("A\r\n\r\nUser\r\na\r\n\r\n----\r\n\r\nB\r\n\r\nUser\r\nb", result.Text);
        Assert.Equal(2, result.PresetCount);
    }

    [Fact]
    public void Secret_and_empty_fields_are_left_out()
    {
        var result = CopyAllFormatter.FormatPreset(
            P("Mail", F("Email", "me@example.com"), Secret("Password", "hunter2"), F("Username", "")));

        Assert.Equal("Mail\r\n\r\nEmail\r\nme@example.com", result.Text);
        Assert.DoesNotContain("hunter2", result.Text);
        Assert.True(result.SkippedSecret);
    }

    [Fact]
    public void A_value_of_only_spaces_counts_as_a_value()
    {
        var result = CopyAllFormatter.FormatPreset(P("X", F("Pad", "  ")));

        Assert.Equal("X\r\n\r\nPad\r\n  ", result.Text);
    }

    [Fact]
    public void An_empty_secret_field_does_not_count_as_skipped()
    {
        var result = CopyAllFormatter.FormatPreset(P("Mail", F("Email", "me@example.com"), Secret("Password", "")));

        Assert.False(result.SkippedSecret);
    }

    [Fact]
    public void A_preset_with_only_secrets_gives_no_text()
    {
        var result = CopyAllFormatter.FormatPreset(P("Bank", Secret("PIN", "1234")));

        Assert.Null(result.Text);
        Assert.Equal(0, result.PresetCount);
        Assert.True(result.SkippedSecret);
    }

    [Fact]
    public void A_preset_without_fields_gives_no_text()
    {
        var result = CopyAllFormatter.FormatPreset(P("Empty"));

        Assert.Null(result.Text);
        Assert.False(result.SkippedSecret);
    }

    [Fact]
    public void A_secret_only_preset_is_skipped_in_a_group_without_a_stray_divider()
    {
        var result = CopyAllFormatter.FormatPresets(
            [P("A", F("User", "a")), P("B", Secret("Password", "b")), P("C", F("User", "c"))]);

        Assert.Equal("A\r\n\r\nUser\r\na\r\n\r\n----\r\n\r\nC\r\n\r\nUser\r\nc", result.Text);
        Assert.Equal(2, result.PresetCount);
        Assert.True(result.SkippedSecret);
    }

    [Fact]
    public void A_group_with_nothing_to_copy_gives_no_text()
    {
        Assert.Null(CopyAllFormatter.FormatPresets([P("B", Secret("Password", "b")), P("C")]).Text);
        Assert.Null(CopyAllFormatter.FormatPresets([]).Text);
    }
}
