# Proposal

## Why

Today each field is copied one at a time. To share or note down a whole preset, such as a test machine's address and port, or every preset in a group, the user has to copy and paste each field separately and type the labels by hand. A "Copy all" for a preset and for a group puts everything on the clipboard at once, in a plain format that pastes cleanly into chat, email or a text file.

## What Changes

- A **Copy all** button in the preset detail header, next to Edit, copies the selected preset as text:
  ```
  Preset Name

  Field label
  Value

  Field label
  Value
  ```
- A **Copy all** icon button in the groups side menu, next to rename and delete, copies every preset in the selected group, or in "All presets", in the order the preset list shows them, with a `----` divider line between presets.
- **Secret fields are never included** in Copy all, and neither are fields without a value. A preset left with nothing to copy is skipped in a group copy. When nothing at all is left, the clipboard is unchanged and a toast says so.
- A toast confirms what was copied and says when hidden fields were left out.
- Ctrl+Shift+C copies all of the selected preset.
- New text in English and Filipino; the user guides describe Copy all.

## Capabilities

### New Capabilities

_None._

### Modified Capabilities

- `clipboard-copy`: adds copying a whole preset and a whole group as formatted text, the rules for what is left out, and the Ctrl+Shift+C shortcut.

## Impact

- **Code**: a new pure text formatter (for example `Services/CopyAllFormatter.cs`), `MainWindow.xaml` / `.xaml.cs` (two buttons, a shortcut and their handlers), using the existing `ClipboardService.SetText`.
- **Localization**: new button, tooltip and toast keys in `en.xaml` and `fil.xaml`.
- **Docs**: the Copying section and the shortcut table of `docs/user-guide/en.md` and `fil.md`; `CHANGELOG.md`.
- **Tests**: unit tests for the formatter (layout, divider, skipped secret and empty fields, skipped presets, ordering).
- **Relation to other changes**: the group button builds on the preset groups side menu (`2026-12-08-1430-add-preset-groups`, implemented but not yet archived). The user guide paragraph about 👁 is also edited by `2026-12-09-0802-auto-hide-revealed-values`, so whichever change lands second must merge the text. No new dependencies, and no change to saved data.
