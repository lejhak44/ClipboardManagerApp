# Spec Delta

## ADDED Requirements

### Requirement: Auto-hide preference for revealed values
Settings SHALL offer a checkbox to turn auto-hide of revealed secret values on or off, and a number box for how many seconds a revealed value stays visible. Auto-hide SHALL be on with 30 seconds by default. The number box SHALL accept whole numbers from 5 to 300 and SHALL be disabled while auto-hide is off. A new value SHALL apply to values revealed after the change.

#### Scenario: Defaults on first run or after an upgrade
- **WHEN** the preferences have no auto-hide values
- **THEN** auto-hide is on and the time is 30 seconds

#### Scenario: Change the time
- **WHEN** the user types 60 in the seconds box and leaves the box or presses Enter
- **THEN** the time is saved at once, and a value revealed afterwards hides after 60 seconds

#### Scenario: Value out of range
- **WHEN** the user enters 2 or 1000 in the seconds box
- **THEN** the box shows and saves 5 or 300 respectively

#### Scenario: Not a number
- **WHEN** the user clears the seconds box or types text that is not a whole number and leaves the box
- **THEN** the box shows the last saved time again and nothing changes

#### Scenario: Turn auto-hide off
- **WHEN** the user unticks the auto-hide checkbox
- **THEN** the choice is saved at once, the seconds box is disabled but keeps its value, and revealed values stay visible until hidden by hand

#### Scenario: Damaged saved time
- **WHEN** the preferences file holds a time outside 5 to 300 seconds
- **THEN** the app uses the nearest allowed value

### Requirement: Settings are grouped into sections
The Settings window SHALL group its options under titled sections: Appearance (theme, language, display size), Window (always on top, start with Windows) and Privacy and security (auto-hide of revealed values, change master PIN). When the window does not fit the screen, its content SHALL scroll so that every option and the Close button stay reachable.

#### Scenario: Find the auto-hide setting
- **WHEN** the user opens Settings
- **THEN** the auto-hide checkbox and seconds box are shown under Privacy and security, next to Change master PIN

#### Scenario: Largest size on a small screen
- **WHEN** the display size is 150% and Settings is taller than the screen's work area
- **THEN** the window fits on the screen and the options can be scrolled into view

#### Scenario: Section titles follow the language
- **WHEN** the user switches the language while Settings is open
- **THEN** the section titles and the new auto-hide texts switch language at once
