# Tasks

## 1. Data model

- [x] 1.1 Add `CredentialField.Id` and carry it through `EditableField` and the editor's result; verify with tests that ids survive a vault save/load, that an old-format vault JSON without ids loads with distinct ids, and that editing a preset keeps each field's id
- [x] 1.2 Add `VaultData.AuditKey`, created on vault creation and at first unlock of a vault without one (then saved); verify with `VaultServiceTests` that a new vault has a 32-byte key, an old vault gets one, and the key survives `ChangePin`

## 2. Recording rules

- [ ] 2.1 Add `AuditEntry` / `AuditChange` with code-based kinds, actions and change types; verify JSON round-trip in a test
- [ ] 2.2 Add `AuditDiff.ComparePresets` and `AuditDiff.Snapshot`; verify with tests every change type (name, color, notes, group, field added, removed, label, value, hidden, reordered), an unchanged save giving no changes, and that a secret value (hidden before, after, or both) never appears in any change, including a field made hidden and a hidden field made visible with a new value
- [ ] 2.3 Add the setting-merge function (same setting within 10 s keeps first old and latest new, dropped when equal); verify with tests for merge, no merge after 10 s or for a different setting, and drop-when-equal

## 3. Encrypted log file

- [ ] 3.1 Add the `SealedFile` helper and `AuditService` (`Open`, `Record`, queue while locked, `Close`, retention, damaged-file set-aside) storing `audit.dat` next to the vault; verify with tests a round-trip, no readable names or values in the file bytes, wrong key and damaged data set aside with a fresh log, queued entries written on `Open`, retention removing old entries, and `Record` returning false when the write fails
- [ ] 3.2 Add `AppSettings.AuditRetentionDays` (clamped 30–3650, default 365); verify with `SettingsServiceTests` defaults, round-trip and clamping

## 4. Hooks

- [ ] 4.1 Open the log after unlock and creation (recording "Vault created" on creation), show the damaged-log message once, and close it on lock and exit; delete `audit.dat` in the forgot-PIN reset and update its warning text; verify in the app the vault-security delta scenarios, including that the log opens after a PIN change and restart
- [ ] 4.2 Record preset create, edit (via `AuditDiff`) and delete, and group create, rename and delete (with related preset ids) in `MainWindow`, showing the "audit log not updated" toast on failure; verify in the app every scenario of "Preset changes are recorded", "Secret values are never recorded" and "Group changes are recorded"
- [ ] 4.3 Record preference changes in the `App` setters (theme, language, size, always on top, start with Windows, auto-hide on/off and seconds, retention) and "Master PIN changed" after a successful PIN change; verify in the app the "Preference changes are recorded" and "Vault events are recorded" scenarios, including a tray change before unlock and Ctrl+wheel resizing producing one entry

## 5. Viewer and history

- [ ] 5.1 Add `AuditText` (localized summaries and change lines from codes) and `AuditLogWindow` (newest first, search, kind filter, details pane, empty state, item filter banner, remembered placement, single instance, rebuilt on language change); verify the `AuditText` output with tests for each action in English, and the "Audit log viewer" and "Audit log follows the language" scenarios in the app
- [ ] 5.2 Add "🕘 History" context menus to preset list items and group entries (not "All presets"), opening the viewer filtered by id; verify the "History of one preset or group" scenarios in the app, including after a rename and a group delete
- [ ] 5.3 Add the "📜 Audit log" button and the retention number box under Privacy and security in Settings, recording a retention change and applying it at once; verify the "Retention of audit entries" scenarios in the app
- [ ] 5.4 Add every new key to `en.xaml` and `fil.xaml`; verify the localization tests pass and the author proofreads the Filipino text
- [ ] 5.5 Add an audit log section to both user guides (what is recorded, what is never recorded and why, History, retention, the damaged-log message), mention it under Settings and in the forgot-PIN text, and add it with the downgrade note to the 1.0.0 "Added" list in `CHANGELOG.md`; verify the user guide tests pass and the author proofreads the Filipino text

## 6. Check

- [ ] 6.1 Run `dotnet build -c Release -warnaserror` and `dotnet test -c Release`; verify both pass
- [ ] 6.2 With the user's running copy stopped, the HKCU Run value backed up, and `CLIPBOARDMANAGER_DATA_DIR` set to a temporary folder, check every delta spec scenario in Light and Dark at 100% and 150%; open `audit.dat` in a hex viewer to confirm nothing is readable; then restore the Run value and restart the user's copy with `--tray`

## Workflow follow-up

- Implement after `2026-12-09-0802-auto-hide-revealed-values` (Settings sections and number box).
- Run `openspec validate 2026-12-09-0831-audit-trail --strict` before archiving.
- Archive the change after the work is merged.
