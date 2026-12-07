using System.Globalization;
using ClipboardManager.Converters;
using ClipboardManager.Models;

namespace ClipboardManager.Tests;

public class ConverterTests
{
    [Fact]
    public void FieldSummary_lists_the_field_labels()
    {
        var fields = new List<CredentialField> { new("Email", "a", false), new("Password", "b", true) };

        object text = new FieldSummaryConverter().Convert(fields, typeof(string), null!, CultureInfo.InvariantCulture);

        Assert.Equal("Email · Password", text);
    }

    [Fact]
    public void FieldSummary_without_fields_uses_the_no_fields_text()
    {
        // Without a running app, Loc returns the key, which shows which text would be used.
        object text = new FieldSummaryConverter().Convert(new List<CredentialField>(), typeof(string), null!, CultureInfo.InvariantCulture);

        Assert.Equal("Main.FieldSummary.None", text);
    }
}
