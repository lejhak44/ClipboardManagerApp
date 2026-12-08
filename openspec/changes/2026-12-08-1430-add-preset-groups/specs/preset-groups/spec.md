## Purpose

Lets users sort their presets into named groups and browse one group at a time from a side menu in the main window.

## ADDED Requirements

### Requirement: Groups side menu
The main window SHALL show a side menu left of the preset list. It SHALL list "All presets" first, then every group sorted by name, each with the number of presets in it. Selecting an entry SHALL limit the preset list to that entry's presets and select the first one.

#### Scenario: Selecting a group
- **WHEN** the user selects a group in the side menu
- **THEN** the preset list shows only the presets of that group and the first of them is selected

#### Scenario: Selecting All presets
- **WHEN** the user selects "All presets"
- **THEN** the preset list shows every preset, grouped or not

#### Scenario: Empty group
- **WHEN** the user selects a group that has no presets while presets exist
- **THEN** the list shows the "no presets found" message and no preset details are shown

#### Scenario: Language is switched
- **WHEN** the user changes the language while the main window is open
- **THEN** the side menu's own texts change language and group names stay as the user typed them

### Requirement: Create a group
The user SHALL be able to create a group from a "New group" button in the side menu by entering its name. A new group SHALL be saved to the vault right away and selected.

#### Scenario: New group saved
- **WHEN** the user clicks "New group", types "Banking" and confirms
- **THEN** "Banking" appears in the side menu with a count of 0 and is selected

#### Scenario: Creation cancelled
- **WHEN** the user closes the group name dialog with Cancel or Esc
- **THEN** no group is created

### Requirement: Group name validation
A group name SHALL be trimmed of surrounding spaces, SHALL NOT be empty, and SHALL be unique among groups ignoring case.

#### Scenario: Empty name
- **WHEN** the user confirms an empty or whitespace-only group name
- **THEN** nothing is saved and an error asks for a name

#### Scenario: Duplicate name
- **WHEN** a group "Work" exists and the user tries to create or rename another group to "work"
- **THEN** nothing is saved and an error says a group with that name already exists

#### Scenario: Changing only the letter case
- **WHEN** the user renames the group "work" to "Work"
- **THEN** the new spelling is saved

### Requirement: Rename a group
The user SHALL be able to rename the selected group. Its presets SHALL stay in it, and the change SHALL be saved right away.

#### Scenario: Group renamed
- **WHEN** the user renames the group "Work" to "Office"
- **THEN** the side menu shows "Office" with the same presets, and it stays selected

#### Scenario: All presets selected
- **WHEN** "All presets" is selected
- **THEN** renaming and deleting a group are not available

### Requirement: Delete a group
The user SHALL be able to delete the selected group after confirming. Deleting a group SHALL NOT delete any preset; its presets SHALL become ungrouped.

#### Scenario: Deletion confirmed
- **WHEN** the user deletes a group that has presets and confirms
- **THEN** the group is removed, "All presets" is selected, and every preset it had is still listed there

#### Scenario: Deletion declined
- **WHEN** the user declines the confirmation
- **THEN** the group and its presets are unchanged

### Requirement: Selected group is remembered
The app SHALL reopen on the side menu entry that was selected last, even after a restart.

#### Scenario: Restart after selecting a group
- **WHEN** the user selects a group, exits, and unlocks the app again
- **THEN** that group is selected

#### Scenario: Remembered group no longer exists
- **WHEN** the remembered group does not exist in the vault, for example after a vault reset
- **THEN** "All presets" is selected

### Requirement: Group names are protected
Group names SHALL be stored only inside the encrypted vault. The unencrypted settings file SHALL NOT contain them.

#### Scenario: Inspecting the settings file
- **WHEN** the user has created and selected the group "Banking" and exits
- **THEN** "Banking" does not appear in `settings.json`

### Requirement: Existing vaults keep working
A vault saved without groups SHALL open with all its presets unchanged, and no group SHALL be created automatically.

#### Scenario: First unlock after upgrading
- **WHEN** a user unlocks a vault created by a version without groups
- **THEN** all presets are listed under "All presets" and the side menu has no groups
