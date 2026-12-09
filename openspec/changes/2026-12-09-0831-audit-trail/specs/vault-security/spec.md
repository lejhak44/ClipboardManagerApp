# Spec Delta

## MODIFIED Requirements

### Requirement: Change the master PIN
An unlocked user SHALL be able to change the master PIN by entering the current PIN once and the new PIN twice. The new PIN SHALL follow the same length rule as on creation. The vault SHALL be re-encrypted with a new salt. The audit log SHALL open with the new PIN and SHALL NOT open with the old one.

#### Scenario: Successful PIN change
- **WHEN** the user enters the correct current PIN and a valid, matching new PIN
- **THEN** the vault is saved under the new PIN, a confirmation is shown, and the old PIN no longer opens it

#### Scenario: Wrong current PIN
- **WHEN** the user enters a wrong current PIN
- **THEN** the PIN is not changed and an error says the current PIN is wrong

#### Scenario: Audit log after a PIN change
- **WHEN** the user changes the PIN, exits, and unlocks with the new PIN
- **THEN** the Audit log shows every earlier entry and the "Master PIN changed" entry

### Requirement: Reset a forgotten PIN
The PIN screen SHALL offer a "forgot PIN" action that deletes the vault and the audit log after an explicit warning. A forgotten PIN SHALL NOT be recoverable in any other way.

#### Scenario: User confirms the reset
- **WHEN** the user chooses "forgot PIN" and confirms the warning that all presets and their history will be lost
- **THEN** the vault file and the audit log file are deleted, the failure count is cleared, and the PIN screen switches to "create" mode

#### Scenario: User cancels the reset
- **WHEN** the user chooses "forgot PIN" and declines the warning
- **THEN** the vault and the audit log are left untouched

### Requirement: Data folder location
The vault SHALL be stored in `%APPDATA%\ClipboardManager`, unless the `CLIPBOARDMANAGER_DATA_DIR` environment variable names another folder. The audit log SHALL be stored in the same folder as the vault.

#### Scenario: Custom data folder for testing
- **WHEN** the app starts with `CLIPBOARDMANAGER_DATA_DIR` set to a folder
- **THEN** the vault, the audit log and preferences are read from and written to that folder only
