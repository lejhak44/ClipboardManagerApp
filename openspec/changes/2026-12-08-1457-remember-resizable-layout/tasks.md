## 1. Rules and preferences

- [x] 1.1 Add the `WindowPlacement` record and shared restore/capture service from the current `MainWindow` code; verify with new tests for the off-screen position and size-limit rules
- [x] 1.2 Add the column fitting function; verify with tests for the minimums, maximums, a narrow window and unchanged widths when there is room
- [x] 1.3 Add `SideMenuWidth`, `PresetListWidth` and the window placements to `AppSettings`; verify they round-trip and an old settings file loads without them

## 2. Main window

- [x] 2.1 Switch the main window to the shared placement service; verify size, position and maximized state survive a restart as before
- [x] 2.2 Nest the grids and add the two splitters with fit, restore and save; verify each splitter changes only its left column, stops at the limits, and the widths survive a restart and a narrow-then-wide window

## 3. Other windows

- [x] 3.1 Remember the preset editor's size and maximized state; verify after Save, Cancel and a restart that it reopens at that size
- [x] 3.2 Remember Help's placement, falling back to beside the main window; verify it after a close, a restart, exit while open, and opening Help while a dialog is up

## 4. Docs

- [ ] 4.1 Describe resizing and what is remembered in both user guides and the 1.0.0 "Added" list in `CHANGELOG.md`; verify the user guide tests pass and the author proofreads the Filipino text

## 5. Check

- [x] 5.1 Run `dotnet build -c Release -warnaserror` and `dotnet test -c Release`; verify both pass
- [x] 5.2 With `CLIPBOARDMANAGER_DATA_DIR` set to a temporary folder, check the delta spec scenarios in the app at 100% and 150% size and in both themes; verify nothing is clipped at the minimum window size

## 6. Positions of all windows

- [x] 6.1 Keep placements in `AppSettings.Windows` and call the shared service from every window, restoring only the position of fixed-size dialogs; verify build and tests pass
- [x] 6.2 Check in the app that the preset editor, PIN screen, Settings, Change PIN, group name and Help reopen where they were left; verify dialog sizes are unchanged
