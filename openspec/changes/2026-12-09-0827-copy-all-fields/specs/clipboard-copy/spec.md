# Spec Delta

## ADDED Requirements

### Requirement: Copy all fields of a preset
The selected preset SHALL have a Copy all button that puts the preset as text on the clipboard: the preset name, a blank line, then each field as its label on one line and its value on the next, with a blank line between fields. Fields SHALL keep the preset's order. Lines SHALL end with Windows line breaks and the text SHALL not end with one.

#### Scenario: Copy a preset with two fields
- **WHEN** the user clicks Copy all on "Test Machine" with fields "Address" = "192.0.2.10" and "Port" = "3389"
- **THEN** the clipboard holds "Test Machine", a blank line, "Address", "192.0.2.10", a blank line, "Port", "3389", each on its own line

#### Scenario: Value spanning several lines
- **WHEN** a copied field's value contains line breaks
- **THEN** the value is copied unchanged under its label

### Requirement: Copy all button in a narrow header
When the preset header is too narrow to show the Copy all label and still leave the preset name enough room, the button SHALL show only its icon and keep its tooltip and screen reader name. It SHALL show its label again once there is room.

#### Scenario: Narrow preset header
- **WHEN** the window or the detail column is made so narrow that the Copy all label would leave the preset name too little room
- **THEN** the Copy all button shows only 📋, its tooltip and screen reader name still say Copy all, and the label comes back when the header is widened again

### Requirement: Copy all of a group
The groups side menu SHALL have a Copy all button that copies every preset in the selected group, or every preset when "All presets" is selected, in the order the preset list shows them. Each preset SHALL use the same text as Copy all of a preset, with a line holding only `----` and a blank line before and after it between presets. The search box SHALL NOT limit which presets are copied.

#### Scenario: Copy a group of two presets
- **WHEN** the user selects a group with presets "A" and "B" and clicks the group's Copy all
- **THEN** the clipboard holds the text of "A", a blank line, `----`, a blank line, and the text of "B"

#### Scenario: Search is active
- **WHEN** the search box hides some presets of the selected group and the user clicks the group's Copy all
- **THEN** every preset of the group is copied, including the hidden ones

#### Scenario: Group without presets
- **WHEN** the selected group has no presets
- **THEN** the group's Copy all button is disabled

### Requirement: Copy all leaves out secret and empty fields
Copy all of a preset or a group SHALL never include secret fields or fields without a value. A preset with nothing left SHALL be left out of a group copy. When nothing at all is left, the clipboard SHALL be unchanged and a toast SHALL say there is nothing to copy. Because the text holds no secrets, it SHALL be copied as plain text.

#### Scenario: Preset with a password
- **WHEN** the user copies all of a preset with "Email" and a secret "Password"
- **THEN** the clipboard holds the preset name, "Email" and its value only, and the toast says hidden fields were not copied

#### Scenario: Preset with only secret fields
- **WHEN** the user copies all of a preset whose only filled fields are secret
- **THEN** the clipboard is unchanged and a toast says there is nothing to copy

#### Scenario: Group with a secret-only preset
- **WHEN** a group holds "A" with a normal field and "B" with only a password, and the user copies all of the group
- **THEN** the clipboard holds only the text of "A", with no divider

### Requirement: Copy all is confirmed
After a Copy all, a toast SHALL name the copied preset or group and how many presets were copied for a group. A failure to reach the clipboard SHALL be reported the same way as for a single field.

#### Scenario: Copy all of a group confirmed
- **WHEN** the user copies all of the group "Work" and two presets are copied
- **THEN** a toast says two presets of "Work" were copied

### Requirement: Copy all shortcut
In the main window, Ctrl+Shift+C SHALL copy all of the selected preset, also while the search box has focus, like Ctrl+1 to Ctrl+9. It SHALL do nothing when no preset is selected. The Copy all button SHALL show the shortcut in its tooltip.

#### Scenario: Shortcut with a preset selected
- **WHEN** a preset is selected and the user presses Ctrl+Shift+C
- **THEN** all of the preset is copied as if Copy all was clicked

#### Scenario: No preset selected
- **WHEN** no preset is selected and the user presses Ctrl+Shift+C
- **THEN** nothing is copied and the clipboard is unchanged
