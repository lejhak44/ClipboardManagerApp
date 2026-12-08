## MODIFIED Requirements

### Requirement: Preset contents
A preset SHALL have a name, a color from a fixed palette of 10 colors, optional notes, an optional group (at most one), and an ordered list of fields. Each field SHALL have a label, a value, and a flag that marks it as secret.

#### Scenario: Preset shown in the list
- **WHEN** a preset is listed in the main window
- **THEN** it shows a colored circle with the first letter of its name, the name, and the labels of its fields

### Requirement: Create a preset
The user SHALL be able to create a preset from the "New Preset" button or with Ctrl+N. A new preset SHALL start with an Email field and a secret Password field, a random palette color, and the group selected in the side menu, or no group when "All presets" is selected.

#### Scenario: New preset from the keyboard
- **WHEN** the user presses Ctrl+N in the main window
- **THEN** the preset editor opens with an empty name, an Email field and a secret Password field

#### Scenario: New preset while a group is selected
- **WHEN** the group "Work" is selected and the user starts a new preset
- **THEN** the editor opens with "Work" chosen as its group

#### Scenario: New preset saved
- **WHEN** the user saves a new preset
- **THEN** it appears in the list, it is selected, and a confirmation toast is shown

### Requirement: Edit a preset
The user SHALL be able to edit the selected preset with the Edit button, Ctrl+E, or a double-click in the list. In the editor the user SHALL be able to change the name, color, notes and group, add Email, Username, Password or custom fields, remove fields, and mark fields as secret.

#### Scenario: Quick-add a password field
- **WHEN** the user clicks "+ Password" in the editor
- **THEN** a field labelled "Password" is added and marked secret

#### Scenario: Secret value hidden in the editor
- **WHEN** a field is marked secret in the editor
- **THEN** its value is masked until the user clicks the reveal button

#### Scenario: Editing is cancelled
- **WHEN** the user closes the editor with Cancel or Esc
- **THEN** the preset is left unchanged

#### Scenario: Preset moved to another group
- **WHEN** a group is selected in the side menu and the user saves one of its presets into another group, or into no group
- **THEN** the side menu selects the preset's new group, or "All presets" for no group, and the preset stays selected

#### Scenario: Group kept when editing other things
- **WHEN** the user changes only the name of a grouped preset and saves
- **THEN** the preset stays in the same group

### Requirement: Delete a preset
The user SHALL be able to delete the selected preset after confirming a warning that this cannot be undone.

#### Scenario: Deletion confirmed
- **WHEN** the user clicks Delete and confirms
- **THEN** the preset and its values are removed from the vault and the first preset remaining in the list is selected

#### Scenario: Deletion declined
- **WHEN** the user clicks Delete and declines
- **THEN** the preset is kept

### Requirement: Sorted, searchable preset list
The preset list SHALL show the presets of the selected side menu entry, sorted by name. A search box SHALL filter them by name or notes, ignoring case. Ctrl+F SHALL focus the search box.

#### Scenario: Search by notes
- **WHEN** the user types text that appears only in a preset's notes
- **THEN** that preset stays in the list and presets that match neither name nor notes are hidden

#### Scenario: Search within a group
- **WHEN** a group is selected and the search text matches only a preset outside that group
- **THEN** that preset is not listed

#### Scenario: No match
- **WHEN** the search matches no preset while presets exist
- **THEN** the list shows a "no presets found" message

#### Scenario: Esc clears the search
- **WHEN** the search box has focus and contains text and the user presses Esc
- **THEN** the search text is cleared instead of hiding the window
