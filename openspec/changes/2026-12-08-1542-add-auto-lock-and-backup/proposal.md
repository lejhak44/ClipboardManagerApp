## Why

Once unlocked, the vault stays open until the app exits, a copied password stays on the clipboard until something replaces it, and there is no way to back up the vault or move it to a new PC. Offices expect all three before staff keep work logins in a tool.

## What Changes

- **Auto-lock**: the vault locks after a period with no keyboard or mouse input, and when Windows is locked, suspended or switched to another user. Choices: never, 1, 5, 15 or 30 minutes; default 15.
- **Lock now**: a button, a tray menu item and Ctrl+L.
- **Clipboard clearing**: a copied secret value is removed from the clipboard after 15, 30 or 60 seconds (default 30, can be turned off), only if the clipboard still holds it. Also on lock and exit.
- **Encrypted backup**: Settings can write all presets and groups to one password-protected file that opens on any PC, and restore from it. Restoring only adds what is missing.
- **BREAKING** (behavior): the PIN is no longer asked only once per run, and secret values no longer stay on the clipboard indefinitely. Both can be turned off.

## Capabilities

### New Capabilities
- `vault-backup`: export the vault to a portable encrypted file and restore from it.

### Modified Capabilities
- `vault-security`: auto-lock and manual lock; unlocking is no longer once per run.
- `app-lifecycle`: reopening after a lock asks for the PIN.
- `clipboard-copy`: secret values are cleared from the clipboard.

## Impact

- `App.xaml.cs` (lock flow, tray item), `MainWindow`, `SettingsWindow`, `VaultService` (shared encrypt/decrypt), `ClipboardService`, `VaultData` (two new settings).
- New backup password dialog and strings in `en` and `fil`; user guide, README, SECURITY.md, CHANGELOG.
- No new dependency. Existing vault files stay readable.
