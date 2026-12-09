## 1. Shared rules

- [ ] 1.1 Move the preset text match to `Preset.Matches` and use it in `MainWindow`; verify with a test for name, notes and case
- [ ] 1.2 Move the copy step (empty field, secret flag, failure message) into one shared helper used by `MainWindow`; verify existing tests pass and Copy behaves as before

## 2. Shortcut and window

- [ ] 2.1 Add the global shortcut service and the `AppSettings` choice with the Settings pills and "unavailable" message; verify changing and turning it off by hand, and that settings without the value get Ctrl+Alt+Space (test)
- [ ] 2.2 Add `QuickPasteWindow` (search, preset list, field list, Ctrl+1 … Ctrl+9, Esc) following theme, size and language; verify every scenario of the spec by keyboard only
- [ ] 2.3 Restore focus to the previous program, show the PIN screen when locked, and close the box on lock if auto-lock exists; verify by pasting into Notepad without clicking

## 3. Finish

- [ ] 3.1 Add strings to `en.xaml` and `fil.xaml`; update both user guides, README and CHANGELOG; verify `dotnet build` with no warnings and `dotnet test` pass
