# clipboard-copy Specification

## Purpose

Copies a field's value to the Windows clipboard in one click or keystroke, without leaking secret values into clipboard history or cloud sync.

## Requirements

### Requirement: Copy a field
Each field of the selected preset SHALL have a Copy button that puts the field's value on the clipboard. A short toast SHALL confirm which field of which preset was copied.

#### Scenario: Copy a field with a value
- **WHEN** the user clicks Copy on a field that has a value
- **THEN** the clipboard holds exactly that value and a toast names the field and the preset

### Requirement: Keyboard copy shortcuts
In the main window, Ctrl+1 to Ctrl+9 (top row or numeric keypad) SHALL copy fields 1 to 9 of the selected preset. Each of the first nine fields SHALL show its shortcut.

#### Scenario: Copy the second field
- **WHEN** the user presses Ctrl+2 while a preset with at least two fields is selected
- **THEN** the second field's value is copied

#### Scenario: Shortcut beyond the last field
- **WHEN** the user presses Ctrl+5 while the selected preset has three fields
- **THEN** nothing is copied

### Requirement: Secret values stay out of clipboard history
When a secret field is copied, the clipboard data SHALL be marked so that Windows clipboard history (Win+V), cloud clipboard sync, and clipboard monitors skip it. Non-secret fields SHALL be copied as plain text.

#### Scenario: Copy a password
- **WHEN** the user copies a secret field and then opens Win+V
- **THEN** the password can be pasted with Ctrl+V but does not appear in clipboard history

### Requirement: Secret values are masked on screen
Secret field values SHALL be shown as a fixed run of dots that does not reveal their length. Each secret field SHALL have a reveal/hide toggle, and revealed values SHALL be masked again when another preset is shown.

#### Scenario: Reveal a password
- **WHEN** the user clicks the reveal button of a secret field
- **THEN** the real value is shown until the user clicks the button again or switches preset

### Requirement: Empty fields are not copied
Copying a field with no value SHALL leave the clipboard unchanged and tell the user to edit the preset to fill it in.

#### Scenario: Copy an empty field
- **WHEN** the user copies a field whose value is empty
- **THEN** the clipboard is unchanged and a toast says the field is empty

### Requirement: Busy clipboard is retried
If another program holds the clipboard, the app SHALL retry a few times before giving up, and SHALL report a failure instead of crashing.

#### Scenario: Clipboard stays locked
- **WHEN** the clipboard stays locked by another program during every retry
- **THEN** a toast says the value could not be copied
