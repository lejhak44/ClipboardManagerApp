## ADDED Requirements

### Requirement: Resizable main window columns
The user SHALL be able to change the width of the groups side menu and of the preset list by dragging the divider on the right of each, or with the arrow keys while a divider has keyboard focus. Resizing one of them SHALL NOT change the width of the other. Each column SHALL keep a minimum width, so that no column can be hidden or squeezed until its controls are unusable.

#### Scenario: Widening the side menu
- **WHEN** the user drags the divider on the right of the side menu to the right
- **THEN** the side menu becomes wider, the preset list keeps its width, and the detail area becomes narrower

#### Scenario: Widening the preset list
- **WHEN** the user drags the divider on the right of the preset list to the right
- **THEN** the preset list becomes wider and longer preset names are shown

#### Scenario: Dragging past a limit
- **WHEN** the user drags a divider far to the left or right
- **THEN** it stops where the resized column or the detail area reaches its limit

### Requirement: Column widths are remembered
The app SHALL restore the side menu and preset list widths the user last set. When the window is too narrow for them, the columns SHALL be shown narrower without forgetting the chosen widths.

#### Scenario: Restart after resizing
- **WHEN** the user resizes both columns, exits, and unlocks the app again
- **THEN** both columns have the chosen widths

#### Scenario: Window made narrow and wide again
- **WHEN** the user has wide columns, makes the window small, and then makes it large again
- **THEN** the columns shrink to fit while the window is small and return to the chosen widths afterwards

#### Scenario: No saved widths
- **WHEN** the preferences have no column widths, for example after an upgrade
- **THEN** the columns have their default widths

## MODIFIED Requirements

### Requirement: Window placement is remembered
The app SHALL restore the last position of every one of its windows, and the last size and maximized state of the main window, the Help window and the preset editor. A dialog without a saved position SHALL open centered. A saved position that would put the title bar off every screen SHALL be ignored, and a saved size SHALL be limited to what the screen and the window's minimum size allow.

#### Scenario: Monitor unplugged
- **WHEN** the window was last on a monitor that is no longer connected
- **THEN** the window opens centered on an available screen at its saved size

#### Scenario: Preset editor reopened
- **WHEN** the user makes the preset editor larger, closes it with Save or Cancel, and opens it again, even after a restart
- **THEN** it opens at the same place and size

#### Scenario: Dialog reopened
- **WHEN** the user moves a fixed-size dialog such as Settings or the PIN screen, closes it, and it is opened again
- **THEN** it opens where it was left, at its usual size

#### Scenario: Help reopened
- **WHEN** the user moves and resizes Help, closes it, and opens it again, even after a restart
- **THEN** it opens at the same place and size

#### Scenario: Help opened for the first time
- **WHEN** Help has no saved placement
- **THEN** it opens beside the main window when there is room, otherwise centered
