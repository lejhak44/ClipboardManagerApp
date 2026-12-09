## Context

The app has no global shortcut. Copying lives in `MainWindow.CopyField` and search in `MainWindow.FilterPreset`. Preferences needed before unlock are kept in `AppSettings`.

## Goals / Non-Goals

**Goals:** a keyboard-only path to a copy, sharing the main window's copy and search rules.

**Non-Goals:** auto-type or auto-paste; recording a custom shortcut; searching field values; editing presets from the box.

## Decisions

- **`RegisterHotKey` on a message-only `HwndSource`** with `MOD_NOREPEAT`. A low-level keyboard hook was rejected: it sees every keystroke, which antivirus tools flag and users should not have to trust.
- **A fixed list of three shortcuts** instead of a key recorder. Ctrl+Alt+V was rejected because it is Paste Special in Office.
- **Share, don't copy:** move the text match to `Preset.Matches(query)` and the copy-with-result-message step into one helper used by both windows, so secret handling cannot drift.
- **Restore focus** by reading `GetForegroundWindow` before showing the box and calling `SetForegroundWindow` on close. Not done when the box closes because the user clicked elsewhere.
- **A new window per use**, not a hidden one: it always starts empty and holds no data after closing.
- **No auto-paste**: typing a password into whatever window has focus is the riskier failure.

## Risks / Trade-offs

- A program running as administrator may refuse the focus return → the value is still on the clipboard.
- The default shortcut may be taken on some PCs → reported in Settings, two alternatives offered.
