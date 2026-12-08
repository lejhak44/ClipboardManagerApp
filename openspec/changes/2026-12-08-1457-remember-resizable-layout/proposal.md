## Why

The main window's side menu and preset list have fixed widths, so long preset names are cut off even when the window is wide and the detail area is mostly empty. The preset editor and Help can be resized, but they forget their size every time they close, and only the main window remembers where it was.

## What Changes

- The **groups side menu** and the **preset list** can be resized by dragging the divider on their right, within limits that keep every column usable.
- Both widths are remembered between runs.
- **Every window** remembers its position: PIN screen, preset editor, Help, Settings, Change PIN and group name.
- The **preset editor** and **Help** also remember their size and maximized state.
- The main window keeps remembering its placement as it does today.

Not included: resizing Help's table of contents, hiding or collapsing columns, a "reset layout" command, and making the fixed-size dialogs resizable.

## Capabilities

### New Capabilities

None.

### Modified Capabilities
- `appearance-settings`: resizable main window columns; remembered column widths; window placement memory extends to every window.

## Impact

- UI: main window layout and where every window opens.
- `settings.json`: new column width and window placement values. Existing files keep working.
- Code: the main window's placement logic moves to a shared place so every window can use it.
- Docs: both user guides and `CHANGELOG.md`. No new UI text and no new dependencies.
