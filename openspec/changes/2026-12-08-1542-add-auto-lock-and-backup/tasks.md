## 1. Lock

- [ ] 1.1 Add `App.Lock()` (see design) and let `MainWindow` close for real while locking; verify by hand that locking with the editor, Settings, Change PIN and a delete confirmation open leaves no window with data and the saved vault unchanged
- [ ] 1.2 Add the Lock button, tray item and Ctrl+L; add `L` to the shortcut map in `UserGuideTests` and verify each of the three locks
- [ ] 1.3 Store the idle limit in `VaultData` (default 15) with a Settings choice; verify an old vault JSON without it loads as 15 (test)
- [ ] 1.4 Add the idle timer with `GetLastInputInfo`; verify the decision function with tests and the 1-minute choice by hand
- [ ] 1.5 Lock on Windows lock, user switch and suspend; verify with Win+L

## 2. Clipboard clearing

- [ ] 2.1 Clear a secret after the stored delay (default 30) using the clipboard sequence number, restarting on each secret copy; verify with tests that a changed clipboard is left alone
- [ ] 2.2 Clear on lock and exit, add the Settings choice and the "clears in N seconds" toast; verify by hand with Ctrl+V and Win+V

## 3. Backup and restore

- [ ] 3.1 Share the seal and open code between the vault and a `CMB1` backup file; verify existing `VaultServiceTests` still pass and new tests cover round trip, wrong password, damaged file and no readable text
- [ ] 3.2 Add the merge method on `VaultData`; verify with tests: new presets added, existing untouched, second restore adds 0, same-named group merged
- [ ] 3.3 Add Back up and Restore buttons in Settings with the PIN check and password dialog (8 characters, entered twice); verify a backup made in one `CLIPBOARDMANAGER_DATA_DIR` restores into a new one

## 4. Finish

- [ ] 4.1 Add all strings to `en.xaml` and `fil.xaml`; verify `LocalizationTests` pass
- [ ] 4.2 Update both user guides, README (features, roadmap), SECURITY.md and CHANGELOG; verify `dotnet build` with no warnings and `dotnet test` pass
