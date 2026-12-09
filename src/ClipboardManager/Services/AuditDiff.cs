using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>
/// Turns presets into audit changes. This is the one place that decides what a change records, and it enforces the
/// rule that a secret value never reaches the log: a field that is hidden before or after a change contributes its
/// label and the fact that something changed, never a value.
/// </summary>
public static class AuditDiff
{
    /// <summary>
    /// What changed from <paramref name="old"/> to <paramref name="new"/>. Empty when nothing did, so no entry is
    /// written. Fields are matched by <see cref="CredentialField.Id"/>.
    /// </summary>
    /// <param name="groupName">The name of a group id (null id or an unknown group gives null).</param>
    public static IReadOnlyList<AuditChange> ComparePresets(Preset old, Preset @new, Func<Guid?, string?> groupName)
    {
        var changes = new List<AuditChange>();

        if (old.Name != @new.Name) changes.Add(new(AuditChangeType.Name, null, old.Name, @new.Name));
        if (!string.Equals(old.Color, @new.Color, StringComparison.OrdinalIgnoreCase))
            changes.Add(new(AuditChangeType.Color, null, old.Color, @new.Color));
        if (old.Notes != @new.Notes) changes.Add(new(AuditChangeType.Notes, null, old.Notes, @new.Notes));
        if (old.GroupId != @new.GroupId)
            changes.Add(new(AuditChangeType.Group, null, groupName(old.GroupId), groupName(@new.GroupId)));

        var oldById = ById(old.Fields);
        var newById = ById(@new.Fields);

        foreach (var f in old.Fields.Where(f => !newById.ContainsKey(f.Id)))
            changes.Add(new(AuditChangeType.FieldRemoved, f.Label, Old: ValueOf(f)));

        foreach (var n in @new.Fields)
        {
            if (!oldById.TryGetValue(n.Id, out var o))
            {
                changes.Add(new(AuditChangeType.FieldAdded, n.Label, New: ValueOf(n)));
                continue;
            }
            if (o.Label != n.Label) changes.Add(new(AuditChangeType.FieldLabel, n.Label, o.Label, n.Label));
            if (o.IsSecret != n.IsSecret)
                changes.Add(new(AuditChangeType.FieldHidden, n.Label, Flag(o.IsSecret), Flag(n.IsSecret)));
            if (o.Value != n.Value)
            {
                changes.Add(o.IsSecret || n.IsSecret
                    ? new(AuditChangeType.FieldValue, n.Label)   // hidden before or after: only that it changed
                    : new(AuditChangeType.FieldValue, n.Label, o.Value, n.Value));
            }
        }

        // Reordering: the fields both versions have, in a different order.
        var keptInOldOrder = old.Fields.Where(f => newById.ContainsKey(f.Id)).Select(f => f.Id);
        var keptInNewOrder = @new.Fields.Where(f => oldById.ContainsKey(f.Id)).Select(f => f.Id);
        if (!keptInOldOrder.SequenceEqual(keptInNewOrder)) changes.Add(new(AuditChangeType.FieldsReordered));

        return changes;
    }

    /// <summary>
    /// The contents of a preset that was created (values as <see cref="AuditChange.New"/>) or deleted (values as
    /// <see cref="AuditChange.Old"/>): its group, notes and fields. Hidden fields are listed by label only.
    /// </summary>
    public static IReadOnlyList<AuditChange> Snapshot(Preset preset, Func<Guid?, string?> groupName, bool deleted)
    {
        var changes = new List<AuditChange>();
        if (groupName(preset.GroupId) is { } group) changes.Add(Value(AuditChangeType.Group, null, group));
        if (preset.Notes.Length > 0) changes.Add(Value(AuditChangeType.Notes, null, preset.Notes));
        foreach (var f in preset.Fields)
            changes.Add(f.IsSecret ? new(AuditChangeType.HiddenField, f.Label) : Value(AuditChangeType.Field, f.Label, f.Value));
        return changes;

        AuditChange Value(AuditChangeType what, string? subject, string value) =>
            deleted ? new(what, subject, Old: value) : new(what, subject, New: value);
    }

    // The value to record for a field that is added or removed: none for a hidden one.
    private static string? ValueOf(CredentialField field) => field.IsSecret ? null : field.Value;

    private static string Flag(bool value) => value ? "true" : "false";

    // Ids are unique by construction; TryAdd keeps the first if a hand-edited vault ever repeats one.
    private static Dictionary<Guid, CredentialField> ById(IEnumerable<CredentialField> fields)
    {
        var map = new Dictionary<Guid, CredentialField>();
        foreach (var f in fields) map.TryAdd(f.Id, f);
        return map;
    }
}
