## Why

To copy a value, users must click the tray icon, find the preset and click Copy, then switch back. People who do this all day in Excel, a browser or an IDE need it from the keyboard without leaving their work.

## What Changes

- A system-wide shortcut (default Ctrl+Alt+Space) opens a small search box over the current app.
- Type to find a preset, pick a field, and it is copied; the box closes and the previous app has focus again, ready for Ctrl+V.
- Settings can switch the shortcut to Ctrl+Shift+Space or Ctrl+Alt+Q, or turn it off. A shortcut taken by another program is reported.
- No automatic typing or pasting.

## Capabilities

### New Capabilities
- `quick-paste`: find and copy a field from anywhere with a global shortcut.

### Modified Capabilities

None.

## Impact

- New `QuickPasteWindow` and a global shortcut service; `App.xaml.cs`, `SettingsWindow`, `AppSettings`.
- The copy action and the preset search move out of `MainWindow` so both windows share them.
- Strings in `en` and `fil`, user guide, README, CHANGELOG. No new dependency.
- Builds on `2026-12-08-1542-add-auto-lock-and-backup` if that is done first: a lock also closes the search box.
