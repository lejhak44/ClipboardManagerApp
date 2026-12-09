## Purpose

Lets users keep a safe copy of their presets and move them to another PC or Windows account, without ever writing them out unencrypted.

## ADDED Requirements

### Requirement: Export an encrypted backup
From Settings, the user SHALL be able to save all presets and groups to a backup file. The app SHALL first ask for the current master PIN, then for a backup password of at least 8 characters entered twice. The file SHALL be readable only with that password and SHALL NOT be tied to a Windows account or PC.

#### Scenario: Successful export
- **WHEN** the user enters the correct PIN, a valid matching password and a file location
- **THEN** the file is written, no name or value in it is readable in a text editor, and a confirmation is shown

#### Scenario: Wrong PIN
- **WHEN** the user enters a wrong master PIN
- **THEN** nothing is written

#### Scenario: Password too short
- **WHEN** the backup password is shorter than 8 characters or the two entries differ
- **THEN** nothing is written and an error explains why

### Requirement: Restore from a backup
From Settings, the user SHALL be able to choose a backup file and enter its password. Restoring SHALL add the presets and groups that the vault does not have, SHALL NOT change or delete existing ones, and SHALL report how many presets were added and how many were already there. A group in the backup with the same name as an existing group, ignoring case, SHALL be merged into it.

#### Scenario: Restore on a new PC
- **WHEN** a user with a new vault restores a backup made on another PC with the right password
- **THEN** all its presets and groups appear

#### Scenario: Restore the same backup twice
- **WHEN** the user restores a backup whose presets are all already in the vault
- **THEN** nothing changes and the result says 0 added

#### Scenario: Wrong password or not a backup
- **WHEN** the password is wrong or the file is damaged or unrelated
- **THEN** the vault is unchanged and an error says the file could not be opened
