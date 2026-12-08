## Context

See proposal.md for motivation and specs for behavior. Relevant current state:

- `VaultData` (in `Models/Models.cs`) holds a flat `Presets` list and is stored as encrypted JSON.
- `MainWindow` has two columns: preset list (search, `ListBox` with the `PresetItem` style, "New preset") and detail. Filtering is one `ICollectionView.Filter` method.
- `PresetEditorWindow.Save_Click` builds a **new** `Preset` object, so any property it does not copy is lost.
- `Themes/Styles.xaml` has no themed `ComboBox` or `ContextMenu`.
- Tests fail on hard-coded UI text, on missing translations and on undocumented keyboard shortcuts.

## Goals / Non-Goals

**Goals:**
- Old vaults load without a migration step.
- Group rules are testable without opening a window.
- Reuse existing styles instead of adding new control templates.

**Non-Goals:**
- See "Not included" in proposal.md.

## Decisions

**Groups are their own list; presets point to them by id.**
`VaultData.Groups` is a list of `PresetGroup { Guid Id; string Name; }`, and `Preset.GroupId` is a nullable `Guid`. A missing value in old JSON deserializes to an empty list and `null`.
Alternative: a group name string on each preset. Rejected because empty groups could not exist, renaming would rewrite every preset, and remembering the selection would put a group name into the unencrypted `settings.json`. Tags (many per preset) were not asked for.

**Group rules live on `VaultData`.**
A name-taken check (ignoring case, excluding the group being renamed) and a delete that also clears `GroupId` on its presets. The window code only calls these and saves through the existing `Persist()`.

**The side menu is a second `ListBox` using the `PresetItem` style.**
Its items are small records (`Id`, name, count), with `Id = null` for "All presets". The list is rebuilt after any change to groups or presets and on language change. The existing `FilterPreset` also checks the selected id. `SelectPreset` switches the side menu first when the preset is not in the selected group, which covers "moved to another group" and the restore at startup.

**Rename and delete are buttons below the side menu**, enabled only when a group is selected.
Alternative: a right-click menu. Rejected because it is harder to discover and needs a new themed template.

**The editor picks the group with `PillRadio` buttons** in a wrapping panel with a limited height and a scroll bar, with "No group" first.
Alternative: a `ComboBox`, which would need a new template to work in the dark theme.

**One `GroupNameWindow` serves both create and rename.** It validates like the preset editor (error key shown in the window) and opens Help on the "presets" topic.

**Layout:** columns of about 170, 260 and remaining width; default window width 1100 and minimum 960 (at 860 the buttons left the preset name unreadable in Filipino). A saved narrower window is already clamped to the minimum when restored.

**Selected group is stored as `AppSettings.LastGroupId`.** An unknown id falls back to "All presets".

## Risks / Trade-offs

- [A build without groups that opens a vault with groups drops them on its next save] → Presets and their values are unaffected. No version has been tagged or released yet, so only private builds are exposed.
- [Three columns are tight at large display sizes on small screens] → The window is already limited to the work area; verify at 150% on a 1366-pixel-wide setting.
- [Many groups make the editor's pill list long] → Limited height with scrolling.
