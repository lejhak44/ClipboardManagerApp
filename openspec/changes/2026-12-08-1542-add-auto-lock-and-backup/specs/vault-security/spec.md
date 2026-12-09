## MODIFIED Requirements

### Requirement: Unlock with the master PIN
When a vault exists, the app SHALL ask for the master PIN and SHALL open the vault only when the PIN is correct. The PIN SHALL be asked at the first unlock of an app run and again after every lock.

#### Scenario: Correct PIN
- **WHEN** the user enters the correct PIN
- **THEN** the main window opens showing the saved presets

#### Scenario: Wrong PIN
- **WHEN** the user enters a wrong PIN
- **THEN** the vault stays locked, the PIN box is cleared, and an error shows how many attempts remain before a temporary lock

#### Scenario: Empty PIN
- **WHEN** the user submits an empty PIN
- **THEN** the app asks the user to enter their PIN and does not count it as a failed attempt

## ADDED Requirements

### Requirement: Auto-lock when idle
The app SHALL lock the unlocked vault after the chosen time with no keyboard or mouse input anywhere in the Windows session. The user SHALL be able to choose never, 1, 5, 15 or 30 minutes in Settings. The default SHALL be 15 minutes. The choice SHALL be stored inside the encrypted vault.

#### Scenario: Idle past the limit
- **WHEN** the limit is 5 minutes and there is no input for 5 minutes
- **THEN** the vault locks

#### Scenario: Working in another app
- **WHEN** the user keeps typing in another program while the app is hidden
- **THEN** the vault stays unlocked

#### Scenario: Auto-lock turned off
- **WHEN** the choice is "never" and the PC is idle for an hour without Windows locking
- **THEN** the vault stays unlocked

### Requirement: Lock with Windows
The app SHALL lock the vault when the Windows session is locked, switched to another user, or suspended, regardless of the idle choice.

#### Scenario: User presses Win+L
- **WHEN** the vault is unlocked and Windows is locked
- **THEN** the vault is locked by the time the user signs back in

### Requirement: Lock now
The user SHALL be able to lock the vault at once from a button in the main window, from the tray menu, and with Ctrl+L.

#### Scenario: Lock from the keyboard
- **WHEN** the user presses Ctrl+L in the main window
- **THEN** the vault locks and the PIN screen is shown

### Requirement: Locking removes everything from view
Locking SHALL close every window that shows vault contents, including open dialogs, discard unsaved edits, drop the decrypted data and overwrite the encryption key. If such a window was visible, the PIN screen SHALL take its place; otherwise the app SHALL stay in the tray. Help and preferences SHALL keep working.

#### Scenario: Locked while editing a preset
- **WHEN** the vault locks while the preset editor is open with unsaved changes
- **THEN** the editor closes without saving, the saved preset is unchanged, and the PIN screen is shown

#### Scenario: Locked while hidden in the tray
- **WHEN** the vault locks while no window is open
- **THEN** no window appears, and opening the app shows the PIN screen
