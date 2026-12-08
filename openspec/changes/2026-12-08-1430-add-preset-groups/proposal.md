## Why

All presets sit in one alphabetical list, so finding a login gets slower as the list grows and unrelated accounts (work, personal, banking) are mixed together. Users need to sort presets into groups and look at one group at a time.

## What Changes

- Add **groups**: the user can create, rename and delete named groups. Deleting a group keeps its presets.
- Add a **side menu** at the left of the main window listing "All presets" and every group, each with its preset count. Selecting an entry filters the preset list.
- A preset can belong to **at most one group**, chosen in the preset editor. A new preset starts in the group that is selected.
- Search works within the selected side menu entry.
- The last selected group is remembered, like the last selected preset.
- The main window gets wider by default and has a larger minimum width to fit the third column.
- Existing vaults open unchanged: their presets have no group until the user assigns one.

Not included: nested groups, a preset in several groups, a "No group" side menu entry, drag-and-drop, group colors or icons, manual group ordering and new keyboard shortcuts.

## Capabilities

### New Capabilities
- `preset-groups`: creating, renaming, deleting and browsing groups through the main window's side menu.

### Modified Capabilities
- `preset-management`: a preset has an optional group; create, edit, delete and the searchable list take the selected group into account.

## Impact

- Vault data: a list of groups and an optional group reference on each preset, inside the encrypted file. The file format header is unchanged.
- `settings.json`: remembers the selected group by id only.
- UI: main window, preset editor, a small new dialog for the group name.
- Text and docs: `en.xaml`, `fil.xaml`, both user guides, `CHANGELOG.md`, `README.md` and its main window screenshots.
- No new dependencies.
