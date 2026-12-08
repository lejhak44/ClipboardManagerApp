## 1. Data

- [x] 1.1 Add `PresetGroup`, `VaultData.Groups` and `Preset.GroupId`, the name-taken check and group deletion that ungroups presets; verify with new tests that deleting keeps every preset, and that the check ignores case and the group being renamed
- [x] 1.2 Add vault tests: groups survive save and unlock, and data without groups loads with an empty group list and ungrouped presets; verify `dotnet test` passes
- [x] 1.3 Add `AppSettings.LastGroupId`; verify a settings test round-trips it

## 2. Group dialog and editor

- [x] 2.1 Add `GroupNameWindow` for create and rename with empty and duplicate name errors; verify both errors show and Cancel/Esc changes nothing
- [x] 2.2 Add the group choice to `PresetEditorWindow` and copy `GroupId` into the saved preset; verify editing only the name keeps the group

## 3. Main window

- [x] 3.1 Add the side menu column with "All presets", groups sorted by name and counts, and set the new widths; verify selecting an entry filters the list and search stays inside it
- [x] 3.2 Add the "New group", rename and delete controls, saving through `Persist()`; verify rename/delete are disabled on "All presets" and deleting a group keeps its presets
- [x] 3.3 Preselect the group for new presets, follow a preset that moves to another group, and restore the last group at startup; verify the matching scenarios in both spec files

## 4. Text and docs

- [ ] 4.1 Add the new keys to `en.xaml` and `fil.xaml`; verify the localization tests pass and the author proofreads the Filipino text
- [x] 4.2 Describe groups in the "presets" topic of both user guides; verify the user guide tests pass
- [x] 4.3 Add groups to `README.md` and to the 1.0.0 "Added" list in `CHANGELOG.md` (not tagged yet), and retake the main window and preset editor screenshots with made-up data; verify the images show the side menu

## 5. Check

- [x] 5.1 Run `dotnet build -c Release -warnaserror` and `dotnet test -c Release`; verify both pass
- [x] 5.2 With `CLIPBOARDMANAGER_DATA_DIR` set to a temporary folder, try create, rename, delete, move and restart in light and dark theme, in both languages and at 150% size; verify no clipped controls and no group names in `settings.json`
