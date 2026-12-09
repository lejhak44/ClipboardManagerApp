using System.Text.Json.Serialization;

namespace ClipboardManager.Models;

// Everything in an audit entry is stored as a code (enum names, setting keys, invariant values), never as UI text,
// so the viewer can show old entries in whatever language is active. Item names and field values are kept as typed.

[JsonConverter(typeof(JsonStringEnumConverter<AuditKind>))]
public enum AuditKind { Preset, Group, Setting, Security }

[JsonConverter(typeof(JsonStringEnumConverter<AuditAction>))]
public enum AuditAction { Created, Edited, Deleted, Renamed, Changed, VaultCreated, PinChanged }

[JsonConverter(typeof(JsonStringEnumConverter<AuditChangeType>))]
public enum AuditChangeType
{
    // An edited preset or a renamed group
    Name, Color, Notes, Group,
    FieldAdded, FieldRemoved, FieldLabel, FieldValue, FieldHidden, FieldsReordered,

    // The contents of a created or deleted preset: a field with its value, or a hidden field (label only)
    Field, HiddenField,

    // A preset left without a group when its group was deleted (Subject = the preset's name)
    PresetUngrouped,

    // A preference (Subject = the setting key, values in invariant form)
    Setting,
}

/// <summary>The preferences the audit log records, as stored in <see cref="AuditEntry.TargetName"/> and the change's subject.</summary>
public static class AuditSettingKey
{
    public const string Theme = "Theme";
    public const string Language = "Language";
    public const string UiScale = "UiScale";
    public const string AlwaysOnTop = "AlwaysOnTop";
    public const string StartWithWindows = "StartWithWindows";
    public const string RevealAutoHide = "RevealAutoHide";
    public const string RevealAutoHideSeconds = "RevealAutoHideSeconds";
    public const string AuditRetentionDays = "AuditRetentionDays";

    /// <summary>How the "Automatic" language (no language chosen) is stored.</summary>
    public const string AutomaticLanguage = "auto";
}

/// <summary>
/// One line of an entry's details. <see cref="Subject"/> is a field label or setting key. <see cref="Old"/> and
/// <see cref="New"/> are null when there is no value to show, which is always the case for a hidden field.
/// </summary>
public sealed record AuditChange(AuditChangeType What, string? Subject = null, string? Old = null, string? New = null);

/// <summary>One recorded add, update or delete.</summary>
public sealed record AuditEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset AtUtc { get; init; } = DateTimeOffset.UtcNow;
    public AuditKind Kind { get; init; }
    public AuditAction Action { get; init; }

    /// <summary>The preset or group the entry is about; null for settings and vault events.</summary>
    public Guid? TargetId { get; init; }

    /// <summary>The item's name at the time, or the setting key.</summary>
    public string TargetName { get; init; } = "";

    /// <summary>Other items the change touched, e.g. the presets ungrouped by a group delete. Used by History.</summary>
    public List<Guid> RelatedIds { get; init; } = [];

    public List<AuditChange> Changes { get; init; } = [];
}
