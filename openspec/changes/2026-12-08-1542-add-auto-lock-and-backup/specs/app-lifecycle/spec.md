## RENAMED Requirements

- FROM: `### Requirement: PIN asked once per run`
- TO: `### Requirement: PIN asked only when the vault is locked`

## MODIFIED Requirements

### Requirement: PIN asked only when the vault is locked
While the vault is unlocked, reopening the app from the tray or a second launch SHALL show the main window directly. After a lock, it SHALL show the PIN screen.

#### Scenario: Reopen from the tray after unlocking
- **WHEN** the user hides the unlocked app and opens it again from the tray before any lock
- **THEN** the main window opens without asking for the PIN

#### Scenario: Reopen after a lock
- **WHEN** the vault has locked and the user opens the app from the tray
- **THEN** the PIN screen is shown
