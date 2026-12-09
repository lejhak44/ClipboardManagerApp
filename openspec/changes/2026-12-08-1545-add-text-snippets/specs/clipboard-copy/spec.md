## MODIFIED Requirements

### Requirement: Copy a field
Each field of the selected preset SHALL have a Copy button that puts the field's value on the clipboard. For a Text field, placeholders SHALL be filled in first (see text-snippets); every other field SHALL be copied exactly as stored. A short toast SHALL confirm which field of which preset was copied.

#### Scenario: Copy a field with a value
- **WHEN** the user clicks Copy on a field that has a value and is not a Text field
- **THEN** the clipboard holds exactly that value and a toast names the field and the preset

#### Scenario: Braces outside a Text field
- **WHEN** the user copies a password that contains `{date}`
- **THEN** the clipboard holds the password as stored
