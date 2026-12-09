## Purpose

Lets users find a preset and copy one of its fields from any program with the keyboard, without opening the main window.

## ADDED Requirements

### Requirement: Global shortcut
While the app runs, a system-wide shortcut SHALL open the quick paste box on top of the current program. The default SHALL be Ctrl+Alt+Space. Settings SHALL offer Ctrl+Alt+Space, Ctrl+Shift+Space, Ctrl+Alt+Q and off, and the choice SHALL apply at once and be remembered.

#### Scenario: Shortcut pressed in another program
- **WHEN** the vault is unlocked and the user presses the shortcut while using a spreadsheet
- **THEN** the quick paste box appears with the search box focused

#### Scenario: Vault locked
- **WHEN** the user presses the shortcut before unlocking or after a lock
- **THEN** the PIN screen is shown and no preset is revealed

#### Scenario: Shortcut already taken
- **WHEN** another program already uses the chosen shortcut
- **THEN** Settings says it is unavailable and the app keeps working

### Requirement: Search and copy
The box SHALL list presets sorted by name and filter them by name or notes as the user types. Enter on a preset SHALL list its fields, and Enter on a field SHALL copy it. Ctrl+1 to Ctrl+9 SHALL copy that field of the highlighted preset directly. Secret values SHALL be masked and copied with the same protection as in the main window.

#### Scenario: Copy a password by keyboard
- **WHEN** the user types part of a preset name, presses Enter, chooses the password field and presses Enter
- **THEN** the password is on the clipboard, kept out of clipboard history, and the box closes

#### Scenario: Direct field shortcut
- **WHEN** a preset is highlighted and the user presses Ctrl+1
- **THEN** its first field is copied and the box closes

#### Scenario: Empty field
- **WHEN** the user chooses a field with no value
- **THEN** the clipboard is unchanged and the box stays open and says the field is empty

### Requirement: Leaving the box
Esc SHALL go back from the field list to the preset list, and close the box from the preset list. The box SHALL also close when it loses focus. After a copy or Esc, focus SHALL return to the program used before.

#### Scenario: Paste right after copying
- **WHEN** the box closes after a copy made while typing in a text editor
- **THEN** pressing Ctrl+V pastes into that editor without clicking it first

#### Scenario: Reopen
- **WHEN** the box is opened again
- **THEN** the search is empty and the preset list is shown
