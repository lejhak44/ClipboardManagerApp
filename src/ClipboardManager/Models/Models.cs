namespace ClipboardManager.Models;

/// <summary>One piece of a login, e.g. "Email" or "Password".</summary>
public sealed class CredentialField
{
    /// <summary>
    /// Stays the same when the field is renamed or moved, so the audit log can tell an edit from a remove and add.
    /// Vaults saved before ids existed get new ones on every load until the next save.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
    public bool IsSecret { get; set; }

    public CredentialField() { }

    public CredentialField(string label, string value, bool isSecret)
    {
        Label = label;
        Value = value;
        IsSecret = isSecret;
    }
}

/// <summary>A named set of presets, shown in the main window's side menu.</summary>
public sealed class PresetGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
}

/// <summary>A named set of credentials, e.g. "Work account" or "Gmail".</summary>
public sealed class Preset
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Color { get; set; } = "#2563EB";
    public string Notes { get; set; } = "";
    /// <summary>The <see cref="PresetGroup"/> it belongs to; null means no group.</summary>
    public Guid? GroupId { get; set; }
    public List<CredentialField> Fields { get; set; } = new();
}

/// <summary>Everything stored inside the encrypted vault file.</summary>
public sealed class VaultData
{
    public List<Preset> Presets { get; set; } = new();
    public List<PresetGroup> Groups { get; set; } = new();
    public bool AlwaysOnTop { get; set; }

    /// <summary>
    /// The random key (32 bytes, Base64) that encrypts audit.dat. Kept here so only someone who can open the vault
    /// can read the log, and so a PIN change, which re-encrypts only the vault, never touches the log.
    /// </summary>
    public string? AuditKey { get; set; }

    public IReadOnlyList<PresetGroup> GroupsByName() =>
        Groups.OrderBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    /// <summary>True if another group (not <paramref name="exceptId"/>) already has this name, ignoring case.</summary>
    public bool IsGroupNameTaken(string name, Guid? exceptId = null) =>
        Groups.Any(g => g.Id != exceptId && g.Name.Equals(name.Trim(), StringComparison.CurrentCultureIgnoreCase));

    /// <summary>Removes the group. Its presets are kept, without a group.</summary>
    public void DeleteGroup(Guid id)
    {
        Groups.RemoveAll(g => g.Id == id);
        foreach (var preset in Presets.Where(p => p.GroupId == id)) preset.GroupId = null;
    }

    /// <summary>
    /// A new vault's contents: two sample presets that show how presets work. The names are passed in
    /// (in the active language) so the model stays free of UI code.
    /// </summary>
    public static VaultData CreateDefault(string workAccountName, string personalAccountName) => new()
    {
        Presets =
        {
            new Preset
            {
                Name = workAccountName,
                Color = "#DC2626",
                Fields = { new("Email", "", false), new("Password", "", true) },
            },
            new Preset
            {
                Name = personalAccountName,
                Color = "#2563EB",
                Fields = { new("Email", "", false), new("Password", "", true) },
            },
        },
    };
}
