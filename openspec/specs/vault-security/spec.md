# vault-security Specification

## Purpose

Protects every saved credential behind a master PIN and keeps it encrypted at rest, so only the same Windows user who knows the PIN can read the vault.

## Requirements

### Requirement: Master PIN creation on first run
When no vault exists, the app SHALL ask the user to create a master PIN before anything else is shown. The PIN SHALL be at least 4 characters long and SHALL be entered twice.

#### Scenario: First launch asks for a new PIN
- **WHEN** the app starts and no vault file exists in the data folder
- **THEN** the PIN screen opens in "create" mode with a PIN box and a confirmation box

#### Scenario: PIN too short
- **WHEN** the user submits a new PIN shorter than 4 characters
- **THEN** no vault is created and an error says the PIN needs at least 4 characters

#### Scenario: Confirmation does not match
- **WHEN** the user submits a new PIN whose confirmation differs
- **THEN** no vault is created, the confirmation box is cleared, and an error says the two PINs do not match

### Requirement: Encryption at rest
The vault SHALL be stored only in encrypted form, using authenticated encryption with a key derived from the master PIN by a deliberately slow key-derivation function and a random salt. The encrypted file SHALL also be bound to the current Windows user account.

#### Scenario: Vault file contains no readable data
- **WHEN** the vault file is opened in a text or hex editor
- **THEN** no preset name, field label or field value is readable

#### Scenario: Vault copied to another account or PC
- **WHEN** a vault file created by one Windows user is opened by a different Windows user or on another PC
- **THEN** the vault does not open and the user is told it was probably created on another Windows account or PC

### Requirement: Unlock with the master PIN
When a vault exists, the app SHALL ask for the master PIN and SHALL open the vault only when the PIN is correct. The PIN SHALL be asked once per app run.

#### Scenario: Correct PIN
- **WHEN** the user enters the correct PIN
- **THEN** the main window opens showing the saved presets

#### Scenario: Wrong PIN
- **WHEN** the user enters a wrong PIN
- **THEN** the vault stays locked, the PIN box is cleared, and an error shows how many attempts remain before a temporary lock

#### Scenario: Empty PIN
- **WHEN** the user submits an empty PIN
- **THEN** the app asks the user to enter their PIN and does not count it as a failed attempt

### Requirement: Temporary lock after repeated wrong PINs
After 5 wrong PINs in a row, the app SHALL refuse further unlock attempts for 30 seconds. The failure count SHALL survive closing and reopening the PIN screen during the same app run.

#### Scenario: Fifth wrong PIN
- **WHEN** the user enters a wrong PIN for the fifth time in a row
- **THEN** unlocking is blocked for 30 seconds and an error says when to try again

#### Scenario: Attempt during the lock
- **WHEN** the user submits a PIN while the 30-second lock is active
- **THEN** the PIN is not checked and the error shows the seconds left

### Requirement: Change the master PIN
An unlocked user SHALL be able to change the master PIN by entering the current PIN once and the new PIN twice. The new PIN SHALL follow the same length rule as on creation. The vault SHALL be re-encrypted with a new salt.

#### Scenario: Successful PIN change
- **WHEN** the user enters the correct current PIN and a valid, matching new PIN
- **THEN** the vault is saved under the new PIN, a confirmation is shown, and the old PIN no longer opens it

#### Scenario: Wrong current PIN
- **WHEN** the user enters a wrong current PIN
- **THEN** the PIN is not changed and an error says the current PIN is wrong

### Requirement: Reset a forgotten PIN
The PIN screen SHALL offer a "forgot PIN" action that deletes the vault after an explicit warning. A forgotten PIN SHALL NOT be recoverable in any other way.

#### Scenario: User confirms the reset
- **WHEN** the user chooses "forgot PIN" and confirms the warning that all presets will be lost
- **THEN** the vault file is deleted, the failure count is cleared, and the PIN screen switches to "create" mode

#### Scenario: User cancels the reset
- **WHEN** the user chooses "forgot PIN" and declines the warning
- **THEN** the vault is left untouched

### Requirement: Crash-safe saving
Each save SHALL write the new vault to a temporary file first and then replace the old one, so an interrupted save never leaves a half-written vault.

#### Scenario: Save interrupted
- **WHEN** the app is killed while it is writing the vault
- **THEN** the previously saved vault still opens with the correct PIN

### Requirement: Damaged vault is reported
If the vault file is not a valid vault, the app SHALL report it as damaged instead of crashing.

#### Scenario: Unrecognized vault file
- **WHEN** the vault file was replaced by unrelated data that the current Windows user can still decrypt
- **THEN** the PIN screen shows an error saying the vault file is damaged or unknown

### Requirement: Key material cleared on exit
When the app exits, it SHALL lock the vault and overwrite the in-memory encryption key.

#### Scenario: App exits
- **WHEN** the user exits the app from the tray menu or Windows signs out
- **THEN** the vault is locked and the next launch asks for the PIN again

### Requirement: Data folder location
The vault SHALL be stored in `%APPDATA%\ClipboardManager`, unless the `CLIPBOARDMANAGER_DATA_DIR` environment variable names another folder.

#### Scenario: Custom data folder for testing
- **WHEN** the app starts with `CLIPBOARDMANAGER_DATA_DIR` set to a folder
- **THEN** the vault and preferences are read from and written to that folder only
