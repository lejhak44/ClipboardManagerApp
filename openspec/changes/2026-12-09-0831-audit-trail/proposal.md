# Proposal

## Why

The app keeps no record of what changed. When a saved address, email or group is suddenly different, or a preset is gone, the user can't tell when it happened or what the old value was. A readable audit trail of every add, update and delete, covering presets, groups and preferences, answers "what changed and when" without exposing passwords.

## What Changes

- Every add, update and delete of a **preset**, a **group** or a **preference** is recorded with the date and time, what it applied to, and the details of the change. Creating the vault and changing the master PIN are recorded too, without any PIN.
- Updates record **old → new** for each changed value. For **secret fields** the entry only says the value changed, and never stores a secret value, old or new.
- A preset that was created or deleted is recorded with its contents, with secret values left out.
- The log is kept in a **separate encrypted file** (`audit.dat`), protected by the master PIN and the Windows account in the same way as the vault. A damaged log never blocks opening the vault.
- A new **Audit log** window (opened from Settings) lists entries newest first, in plain language, with a search box, a filter by kind (presets, groups, settings, security) and a details pane.
- Right-clicking a preset in the preset list or a group in the side menu offers **History**, which opens the Audit log filtered to that item. Earlier names count too, so the item can be found after a rename.
- A new setting, **Keep audit log for N days** (default 365), removes older entries automatically.
- View only: nothing can be restored or undone from the log. A restore feature can be a later change.
- Not recorded: window positions and sizes, column widths, the last selected preset or group, and other UI state.
- New text in English and Filipino; the user guides describe the audit log, what is and isn't recorded, and why secrets are left out.

## Capabilities

### New Capabilities

- `audit-log`: recording changes to presets, groups, preferences and the vault; keeping the record encrypted and limited in age; and showing it, overall or per item.

### Modified Capabilities

- `vault-security`: "Forgot PIN" reset also deletes the audit log, because it can't be read without the old PIN; after a PIN change the log opens with the new PIN only; the audit log lives in the data folder next to the vault.

## Impact

- **Code**: new `Models/AuditEntry.cs`, `Services/AuditService.cs` (encrypted file, queue, retention), a pure change-description helper (`AuditDiff`), `Views/AuditLogWindow.xaml(.cs)`. Hooks in `MainWindow` (preset and group add, edit and delete; context menus), `App` setters (preferences), `UnlockWindow` (vault created, reset), `ChangePinWindow` (PIN changed), `SettingsWindow` (open log, retention days).
- **Crypto**: reuses the vault's AES-GCM + DPAPI approach with a random key stored inside the vault (`VaultData.AuditKey`). Fields get a stable id in the vault (additive). No new dependencies.
- **Localization**: many new keys (viewer, action names, setting names, context menu) in `en.xaml` and `fil.xaml`.
- **Docs**: a new audit log section in both user guides, plus Settings; `CHANGELOG.md`.
- **Tests**: change description (including that secret values never appear), encryption round-trip, wrong key, damaged file, retention, setting-change merging, the log opening after a PIN change, and loading a vault saved before field ids existed.
- **Relation to other changes**: builds on the sections and the number box pattern of `2026-12-09-0802-auto-hide-revealed-values` (retention goes under "Privacy and security"), and records its auto-hide preferences. Should be implemented after it.
