using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>What Copy all produced.</summary>
/// <param name="Text">The text for the clipboard, or null when nothing was left to copy.</param>
/// <param name="PresetCount">How many presets are in <paramref name="Text"/>.</param>
/// <param name="SkippedSecret">True when at least one filled secret field was left out.</param>
public sealed record CopyAllResult(string? Text, int PresetCount, bool SkippedSecret);

/// <summary>
/// Builds the plain text of Copy all: the preset name, a blank line, then each field as its label and its value on
/// two lines, with a blank line between fields and a <c>----</c> line between presets. Secret fields and fields
/// without a value are never included, so the text can go to the clipboard as ordinary text.
/// </summary>
public static class CopyAllFormatter
{
    private const string NewLine = "\r\n";
    private const string PresetDivider = NewLine + NewLine + "----" + NewLine + NewLine;

    public static CopyAllResult FormatPreset(Preset preset) => FormatPresets([preset]);

    /// <summary>The presets in the given order. A preset with nothing left to copy is skipped, with no divider.</summary>
    public static CopyAllResult FormatPresets(IEnumerable<Preset> presets)
    {
        var blocks = new List<string>();
        bool skippedSecret = false;

        foreach (var preset in presets)
        {
            skippedSecret |= preset.Fields.Any(f => f.IsSecret && HasValue(f));
            var fields = preset.Fields.Where(f => !f.IsSecret && HasValue(f)).ToList();
            if (fields.Count == 0) continue;

            blocks.Add(string.Join(NewLine + NewLine,
                fields.Select(f => f.Label + NewLine + f.Value).Prepend(preset.Name)));
        }

        return new CopyAllResult(blocks.Count == 0 ? null : string.Join(PresetDivider, blocks), blocks.Count, skippedSecret);
    }

    // Same rule as FieldViewModel.IsEmpty: only an empty string counts as no value, so spaces are copied as typed.
    private static bool HasValue(CredentialField field) => !string.IsNullOrEmpty(field.Value);
}
