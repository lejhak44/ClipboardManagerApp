namespace ClipboardManager.Models;

/// <summary>One piece of a login, e.g. "Email" or "Password".</summary>
public sealed class CredentialField
{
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

/// <summary>A named group of credentials, e.g. "Work account" or "Gmail".</summary>
public sealed class Preset
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Color { get; set; } = "#2563EB";
    public string Notes { get; set; } = "";
    public List<CredentialField> Fields { get; set; } = new();

}

/// <summary>Everything stored inside the encrypted vault file.</summary>
public sealed class VaultData
{
    public List<Preset> Presets { get; set; } = new();
    public bool AlwaysOnTop { get; set; }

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
