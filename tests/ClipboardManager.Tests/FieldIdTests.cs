using System.Text.Json;
using ClipboardManager.Models;
using ClipboardManager.ViewModels;

namespace ClipboardManager.Tests;

/// <summary>Field ids let the audit log tell a renamed or moved field from a removed and added one.</summary>
public class FieldIdTests
{
    [Fact]
    public void Ids_survive_a_save_and_load()
    {
        var data = new VaultData { Presets = { new Preset { Fields = { new("Email", "a", false), new("Password", "b", true) } } } };
        var ids = data.Presets[0].Fields.Select(f => f.Id).ToList();

        var loaded = JsonSerializer.Deserialize<VaultData>(JsonSerializer.SerializeToUtf8Bytes(data))!;

        Assert.Equal(ids, loaded.Presets[0].Fields.Select(f => f.Id));
    }

    [Fact]
    public void A_vault_saved_before_ids_existed_loads_with_distinct_ids()
    {
        // The JSON an older build wrote: fields without "Id".
        const string oldJson = """
            {"Presets":[{"Id":"6aa5dc7b-6d82-4abc-88e2-73741fc66e50","Name":"Mail","Color":"#2563EB","Notes":"","GroupId":null,
              "Fields":[{"Label":"Email","Value":"me@example.com","IsSecret":false},{"Label":"Password","Value":"x","IsSecret":true}]}],
             "Groups":[],"AlwaysOnTop":false}
            """;

        var fields = JsonSerializer.Deserialize<VaultData>(oldJson)!.Presets[0].Fields;

        Assert.All(fields, f => Assert.NotEqual(Guid.Empty, f.Id));
        Assert.NotEqual(fields[0].Id, fields[1].Id);
        Assert.Equal("me@example.com", fields[0].Value);
    }

    [Fact]
    public void Editing_keeps_each_fields_id_and_new_fields_get_new_ones()
    {
        var original = new CredentialField("Email", "me@example.com", false);

        var edited = EditableField.From(original);
        edited.Label = "  Work email ";
        edited.Value = "new@example.com";
        edited.IsSecret = true;
        var saved = edited.ToField();

        Assert.Equal(original.Id, saved.Id);
        Assert.Equal("Work email", saved.Label);
        Assert.Equal("new@example.com", saved.Value);
        Assert.True(saved.IsSecret);

        var added = new EditableField("Port", "3389", false).ToField();
        Assert.NotEqual(Guid.Empty, added.Id);
        Assert.NotEqual(original.Id, added.Id);
    }
}
