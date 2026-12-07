# preset-management Specification

## Purpose

Lets users organize their logins into named presets, such as one preset per account, each holding the fields they want to copy.

## Requirements

### Requirement: Preset contents
A preset SHALL have a name, a color from a fixed palette of 10 colors, optional notes, and an ordered list of fields. Each field SHALL have a label, a value, and a flag that marks it as secret.

#### Scenario: Preset shown in the list
- **WHEN** a preset is listed in the main window
- **THEN** it shows a colored circle with the first letter of its name, the name, and the labels of its fields

### Requirement: Create a preset
The user SHALL be able to create a preset from the "New Preset" button or with Ctrl+N. A new preset SHALL start with an Email field and a secret Password field, and a random palette color.

#### Scenario: New preset from the keyboard
- **WHEN** the user presses Ctrl+N in the main window
- **THEN** the preset editor opens with an empty name, an Email field and a secret Password field

#### Scenario: New preset saved
- **WHEN** the user saves a new preset
- **THEN** it appears in the list, it is selected, and a confirmation toast is shown

### Requirement: Edit a preset
The user SHALL be able to edit the selected preset with the Edit button, Ctrl+E, or a double-click in the list. In the editor the user SHALL be able to change the name, color and notes, add Email, Username, Password or custom fields, remove fields, and mark fields as secret.

#### Scenario: Quick-add a password field
- **WHEN** the user clicks "+ Password" in the editor
- **THEN** a field labelled "Password" is added and marked secret

#### Scenario: Secret value hidden in the editor
- **WHEN** a field is marked secret in the editor
- **THEN** its value is masked until the user clicks the reveal button

#### Scenario: Editing is cancelled
- **WHEN** the user closes the editor with Cancel or Esc
- **THEN** the preset is left unchanged

### Requirement: Preset validation
The editor SHALL refuse to save a preset without a name or with a field that has no label.

#### Scenario: Missing preset name
- **WHEN** the user saves with an empty or whitespace-only name
- **THEN** the preset is not saved, an error asks for a name, and the name box gets focus

#### Scenario: Field without a label
- **WHEN** the user saves with a field whose label is empty
- **THEN** the preset is not saved and an error asks for a label on every field

### Requirement: Delete a preset
The user SHALL be able to delete the selected preset after confirming a warning that this cannot be undone.

#### Scenario: Deletion confirmed
- **WHEN** the user clicks Delete and confirms
- **THEN** the preset and its values are removed from the vault and the first remaining preset is selected

#### Scenario: Deletion declined
- **WHEN** the user clicks Delete and declines
- **THEN** the preset is kept

### Requirement: Sorted, searchable preset list
The preset list SHALL be sorted by name. A search box SHALL filter it by name or notes, ignoring case. Ctrl+F SHALL focus the search box.

#### Scenario: Search by notes
- **WHEN** the user types text that appears only in a preset's notes
- **THEN** that preset stays in the list and presets that match neither name nor notes are hidden

#### Scenario: No match
- **WHEN** the search matches no preset while presets exist
- **THEN** the list shows a "no presets found" message

#### Scenario: Esc clears the search
- **WHEN** the search box has focus and contains text and the user presses Esc
- **THEN** the search text is cleared instead of hiding the window

### Requirement: Last selected preset is remembered
The app SHALL reopen on the preset that was selected last, even after a restart.

#### Scenario: Restart after selecting a preset
- **WHEN** the user selects a preset, exits, and unlocks the app again
- **THEN** that preset is selected

### Requirement: Sample presets for a new vault
A newly created vault SHALL contain two generic sample presets that show how presets work: a work account (red) and a personal account (blue). Each SHALL have an empty Email field and an empty secret Password field. Sample presets SHALL NOT name any real company. Vaults that already exist SHALL NOT be changed.

#### Scenario: First unlock after creating a vault
- **WHEN** the user creates a vault and the main window opens
- **THEN** the two sample presets are listed, each with an empty Email field and an empty secret Password field

#### Scenario: Existing vault keeps its presets
- **WHEN** a user who already has a vault upgrades to this version and unlocks it
- **THEN** their presets are exactly as before and no sample presets are added

### Requirement: Changes are saved immediately
Every create, edit and delete SHALL be written to the vault right away. If saving fails, the app SHALL show an error.

#### Scenario: Save fails
- **WHEN** the vault cannot be written, for example because the disk is full
- **THEN** an error message explains that saving failed
