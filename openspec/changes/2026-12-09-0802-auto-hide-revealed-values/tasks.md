# Tasks

## 1. Preferences

- [x] 1.1 Add `RevealAutoHide` (default true) and `RevealAutoHideSeconds` (default 30, clamped to 5–300 in the setter) with their constants to `AppSettings`; verify with `SettingsServiceTests` that a missing file and an old file without the values give true/30, that both round-trip, and that 2 and 1000 in the file load as 5 and 300
- [x] 1.2 Add `App.SetRevealAutoHide(bool)` and `App.SetRevealAutoHideSeconds(int)` that store and save, following `SetAlwaysOnTop`; verify the build passes

## 2. Reveal countdown in the main window

- [x] 2.1 Add `Reveal(TimeSpan?)` and `StopAutoHide()` to `FieldViewModel` with a one-shot `DispatcherTimer`, where setting `IsRevealed = false` stops it; verify with new STA tests that a short timeout masks the value and updates `RevealIcon`, `null` never masks, a manual hide plus a second reveal restarts the full time, two fields mask independently, and `StopAutoHide` leaves the value as it is
- [ ] 2.2 Make `MainWindow.Reveal_Click` call `Reveal` with the time from settings (or `null` when off), and stop all countdowns in `ShowPreset` before replacing or clearing the fields; verify in the app that a revealed password hides after the set time, that switching preset still masks at once, and that the preset editor's reveal is unchanged
- [ ] 2.3 Update the 👁 paragraph in the Copying section of `docs/user-guide/en.md` and `fil.md` to say revealed values hide again by themselves after the set time; verify the user guide tests pass and the author proofreads the Filipino text

## 3. Settings window

- [ ] 3.1 Add the `SectionHeader` style to `Styles.xaml`, and regroup `SettingsWindow.xaml` into Appearance, Window, and Privacy and security, with the card inside a `ScrollViewer` root and `MaxHeight` set to the work area height on load; verify at 100% that the layout looks like before apart from the headings, and at 150% on a small work area that Settings fits on screen and scrolls to the Close button
- [ ] 3.2 Add the auto-hide checkbox and the digits-only seconds box (paste filter, `MaxLength` 3, commit on focus loss, Enter and close, clamp and write back, empty restores the saved value, disabled while the checkbox is off), with an accessible name for the box; verify each scenario of "Auto-hide preference for revealed values" in the app, including that Enter in the box does not close Settings
- [ ] 3.3 Add `Settings.Section.*` and `Settings.AutoHide*` to `en.xaml` and `fil.xaml`, remove `Settings.Window` and `Settings.Security`, and mention auto-hide in `Main.Settings.ToolTip`; verify the localization tests pass, a language switch with Settings open updates every new text, and the author proofreads the Filipino text
- [ ] 3.4 Describe the three sections and the auto-hide setting in the Settings section of both user guides, and add the feature to the 1.0.0 "Added" list in `CHANGELOG.md`; verify the user guide tests pass and the author proofreads the Filipino text

## 4. Check

- [ ] 4.1 Run `dotnet build -c Release -warnaserror` and `dotnet test -c Release`; verify both pass
- [ ] 4.2 With the user's running copy stopped and `CLIPBOARDMANAGER_DATA_DIR` set to a temporary folder, check every scenario in both delta specs in Light and Dark at 100% and 150%; verify nothing is clipped, then restart the user's copy with `--tray`

## Workflow follow-up

- Run `openspec validate 2026-12-09-0802-auto-hide-revealed-values --strict` before archiving.
- Archive the change after the work is merged.
