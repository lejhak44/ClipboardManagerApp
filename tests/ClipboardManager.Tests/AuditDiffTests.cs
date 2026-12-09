using System.Text.Json;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public class AuditDiffTests
{
    private const string OldSecret = "old-S3cret!";
    private const string NewSecret = "new-S3cret!";

    private static readonly Guid Work = Guid.NewGuid();
    private static readonly Guid Remote = Guid.NewGuid();

    private static string? GroupName(Guid? id) => id == Work ? "Work" : id == Remote ? "Remote Desktop" : null;

    private static CredentialField F(string label, string value, bool secret = false) => new(label, value, secret);

    private static Preset Sample() => new()
    {
        Name = "Test Machine",
        Color = "#2563EB",
        Notes = "rack 3",
        GroupId = Work,
        Fields = { F("Address", "192.0.2.10"), F("Port", "3389"), F("Password", OldSecret, secret: true) },
    };

    /// <summary>A deep copy with the same ids, as the editor returns it.</summary>
    private static Preset Copy(Preset p) => new()
    {
        Id = p.Id, Name = p.Name, Color = p.Color, Notes = p.Notes, GroupId = p.GroupId,
        Fields = p.Fields.Select(f => new CredentialField(f.Label, f.Value, f.IsSecret) { Id = f.Id }).ToList(),
    };

    private static IReadOnlyList<AuditChange> Diff(Preset old, Preset @new) => AuditDiff.ComparePresets(old, @new, GroupName);

    private static void AssertNoSecret(IEnumerable<AuditChange> changes)
    {
        string json = JsonSerializer.Serialize(changes);
        Assert.DoesNotContain(OldSecret, json);
        Assert.DoesNotContain(NewSecret, json);
    }

    [Fact]
    public void Saving_without_changes_gives_no_changes()
    {
        var old = Sample();
        Assert.Empty(Diff(old, Copy(old)));
    }

    [Fact]
    public void Name_color_notes_and_group_record_old_and_new()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Name = "Test PC";
        @new.Color = "#DC2626";
        @new.Notes = "rack 4";
        @new.GroupId = Remote;

        Assert.Equal(
            [
                new AuditChange(AuditChangeType.Name, null, "Test Machine", "Test PC"),
                new AuditChange(AuditChangeType.Color, null, "#2563EB", "#DC2626"),
                new AuditChange(AuditChangeType.Notes, null, "rack 3", "rack 4"),
                new AuditChange(AuditChangeType.Group, null, "Work", "Remote Desktop"),
            ],
            Diff(old, @new));
    }

    [Fact]
    public void Moving_out_of_a_group_records_null_as_the_new_group()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.GroupId = null;

        Assert.Equal([new AuditChange(AuditChangeType.Group, null, "Work", null)], Diff(old, @new));
    }

    [Fact]
    public void Color_in_other_letter_case_is_not_a_change()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Color = "#2563eb";
        Assert.Empty(Diff(old, @new));
    }

    [Fact]
    public void A_field_value_records_old_and_new()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Fields[0].Value = "192.0.2.20";

        Assert.Equal([new AuditChange(AuditChangeType.FieldValue, "Address", "192.0.2.10", "192.0.2.20")], Diff(old, @new));
    }

    [Fact]
    public void Fields_added_and_removed_record_their_values_but_hidden_ones_only_their_label()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Fields.RemoveAt(1);                                  // Port
        @new.Fields.RemoveAt(1);                                  // Password (hidden)
        @new.Fields.Add(F("User", "admin"));
        @new.Fields.Add(F("PIN", NewSecret, secret: true));

        var changes = Diff(old, @new);

        Assert.Equal(
            [
                new AuditChange(AuditChangeType.FieldRemoved, "Port", Old: "3389"),
                new AuditChange(AuditChangeType.FieldRemoved, "Password"),
                new AuditChange(AuditChangeType.FieldAdded, "User", New: "admin"),
                new AuditChange(AuditChangeType.FieldAdded, "PIN"),
            ],
            changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void A_renamed_field_is_one_label_change_not_a_remove_and_add()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Fields[0].Label = "Host";

        Assert.Equal([new AuditChange(AuditChangeType.FieldLabel, "Host", "Address", "Host")], Diff(old, @new));
    }

    [Fact]
    public void Reordering_fields_is_recorded_once()
    {
        var old = Sample();
        var @new = Copy(old);
        (@new.Fields[0], @new.Fields[1]) = (@new.Fields[1], @new.Fields[0]);

        Assert.Equal([new AuditChange(AuditChangeType.FieldsReordered)], Diff(old, @new));
    }

    [Fact]
    public void Removing_a_field_alone_is_not_a_reorder()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Fields.RemoveAt(0);

        Assert.DoesNotContain(Diff(old, @new), c => c.What == AuditChangeType.FieldsReordered);
    }

    [Fact]
    public void A_changed_password_records_only_that_it_changed()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Fields[2].Value = NewSecret;

        var changes = Diff(old, @new);

        Assert.Equal([new AuditChange(AuditChangeType.FieldValue, "Password")], changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void A_field_made_hidden_records_the_flag_but_not_its_value()
    {
        var old = Sample();
        old.Fields.Add(F("PIN", OldSecret));
        var @new = Copy(old);
        @new.Fields[3].IsSecret = true;

        var changes = Diff(old, @new);

        Assert.Equal([new AuditChange(AuditChangeType.FieldHidden, "PIN", "false", "true")], changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void A_field_made_hidden_with_a_new_value_records_no_value()
    {
        var old = Sample();
        old.Fields.Add(F("PIN", OldSecret));
        var @new = Copy(old);
        @new.Fields[3].IsSecret = true;
        @new.Fields[3].Value = NewSecret;

        var changes = Diff(old, @new);

        Assert.Equal(
            [new AuditChange(AuditChangeType.FieldHidden, "PIN", "false", "true"), new AuditChange(AuditChangeType.FieldValue, "PIN")],
            changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void A_hidden_field_made_visible_with_a_new_value_records_no_value()
    {
        var old = Sample();
        var @new = Copy(old);
        @new.Fields[2].IsSecret = false;
        @new.Fields[2].Value = NewSecret;

        var changes = Diff(old, @new);

        Assert.Equal(
            [new AuditChange(AuditChangeType.FieldHidden, "Password", "true", "false"), new AuditChange(AuditChangeType.FieldValue, "Password")],
            changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void A_created_preset_lists_group_notes_and_fields_with_hidden_ones_by_label_only()
    {
        var changes = AuditDiff.Snapshot(Sample(), GroupName, deleted: false);

        Assert.Equal(
            [
                new AuditChange(AuditChangeType.Group, New: "Work"),
                new AuditChange(AuditChangeType.Notes, New: "rack 3"),
                new AuditChange(AuditChangeType.Field, "Address", New: "192.0.2.10"),
                new AuditChange(AuditChangeType.Field, "Port", New: "3389"),
                new AuditChange(AuditChangeType.HiddenField, "Password"),
            ],
            changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void A_deleted_preset_keeps_its_contents_as_old_values()
    {
        var preset = Sample();
        preset.GroupId = null;
        preset.Notes = "";

        var changes = AuditDiff.Snapshot(preset, GroupName, deleted: true);

        Assert.Equal(
            [
                new AuditChange(AuditChangeType.Field, "Address", Old: "192.0.2.10"),
                new AuditChange(AuditChangeType.Field, "Port", Old: "3389"),
                new AuditChange(AuditChangeType.HiddenField, "Password"),
            ],
            changes);
        AssertNoSecret(changes);
    }

    [Fact]
    public void An_entry_survives_a_json_round_trip_with_its_codes_as_text()
    {
        var entry = new AuditEntry
        {
            AtUtc = new DateTimeOffset(2026, 12, 9, 1, 2, 3, TimeSpan.Zero),
            Kind = AuditKind.Preset,
            Action = AuditAction.Edited,
            TargetId = Guid.NewGuid(),
            TargetName = "Test Machine",
            RelatedIds = [Guid.NewGuid()],
            Changes = [new(AuditChangeType.FieldValue, "Address", "192.0.2.10", "192.0.2.20")],
        };

        string json = JsonSerializer.Serialize(entry);
        var back = JsonSerializer.Deserialize<AuditEntry>(json)!;

        Assert.Contains("\"Edited\"", json);
        Assert.Contains("\"FieldValue\"", json);
        Assert.Equal(entry.Id, back.Id);
        Assert.Equal(entry.AtUtc, back.AtUtc);
        Assert.Equal(entry.Kind, back.Kind);
        Assert.Equal(entry.Action, back.Action);
        Assert.Equal(entry.TargetId, back.TargetId);
        Assert.Equal(entry.TargetName, back.TargetName);
        Assert.Equal(entry.RelatedIds, back.RelatedIds);
        Assert.Equal(entry.Changes, back.Changes);
    }
}
