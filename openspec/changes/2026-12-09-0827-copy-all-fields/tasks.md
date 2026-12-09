# Tasks

## 1. Formatter

- [x] 1.1 Add `CopyAllFormatter` with `FormatPreset` and `FormatPresets` returning `CopyAllResult` (text or null, preset count, secrets-skipped flag); verify with new tests the exact text for one and several fields, `\r\n` line breaks with no trailing break, the `----` divider between presets, multi-line values kept as is, secret and empty fields left out, a secret-only preset left out of a group with no stray divider, null text when nothing is left, and the skipped flag set only when a filled secret field was dropped

## 2. Main window

- [x] 2.1 Add the "📋 Copy all" button to the preset detail header and its handler (plain clipboard text, toasts for copied, secrets skipped, nothing to copy and failure); verify in the app the scenarios of "Copy all fields of a preset", "Copy all leaves out secret and empty fields" and "Copy all is confirmed", and paste the result into Notepad
- [x] 2.2 Add the 📋 group button to the side menu row, enabled for any entry with presets including "All presets", copying `_presets` in the group in the list's sort order regardless of search; verify in the app the scenarios of "Copy all of a group", including with an active search and after adding, moving and deleting presets
- [x] 2.3 Handle Ctrl+Shift+C in `Window_PreviewKeyDown` before the Ctrl-only check; verify in the app the "Copy all shortcut" scenarios, also with focus in the search box
- [ ] 2.4 Add `Main.CopyAll*`, `Main.CopyGroup.ToolTip` and the `Toast.*` keys (with `Toast.CopiedGroup.One` for a single preset) to `en.xaml` and `fil.xaml`; verify the localization tests pass and the author proofreads the Filipino text
- [ ] 2.5 Describe Copy all (format, what is left out and why) in the Copying section of both user guides, add Ctrl+Shift+C to their shortcut tables, and add the feature to the 1.0.0 "Added" list in `CHANGELOG.md`; verify the user guide tests pass and the author proofreads the Filipino text
- [x] 2.6 Make the Copy all button icon-only when the preset name would get less than 160 DIP with its label, keeping the tooltip and the screen reader name; verify in the app the "Narrow preset header" scenario in English and Filipino, at 100% and 150%, by resizing the window and the detail column, and that the button doesn't flicker at the edge

## 3. Check

- [x] 3.1 Run `dotnet build -c Release -warnaserror` and `dotnet test -c Release`; verify both pass
- [x] 3.2 With the user's running copy stopped and `CLIPBOARDMANAGER_DATA_DIR` set to a temporary folder, check the delta spec scenarios in Light and Dark at 100% and 150% and at the minimum window size; verify the header and side menu buttons are not clipped, then restart the user's copy with `--tray`

## Workflow follow-up

- Run `openspec validate 2026-12-09-0827-copy-all-fields --strict` before archiving.
- Archive the change after the work is merged.
