# appearance-settings Specification

## Purpose

Lets users adapt how the app looks and behaves (theme, display size, window behavior), with every preference applied and saved the moment it changes.

## Requirements

### Requirement: Light, Dark and Auto theme
The user SHALL be able to choose a Light, Dark or Auto theme in Settings and in the tray menu. Auto SHALL follow the Windows app theme and update while the app runs. The main window SHALL have a one-click toggle between Light and Dark.

#### Scenario: Switch to Dark
- **WHEN** the user picks Dark
- **THEN** every open window, including its title bar, switches to the dark colors at once

#### Scenario: Windows theme changes while on Auto
- **WHEN** the theme is Auto and the user switches Windows from light to dark mode
- **THEN** the app switches to dark colors without a restart

### Requirement: Display size
The user SHALL be able to scale all text and controls to 90%, 100%, 115%, 130% or 150% from Settings or the tray menu. In the main window, Ctrl+Plus, Ctrl+Minus, Ctrl+0 and Ctrl+mouse wheel SHALL change the size. Windows SHALL stay on screen after growing.

#### Scenario: Zoom in from the keyboard
- **WHEN** the user presses Ctrl+Plus in the main window at 100%
- **THEN** all windows scale to 115% and a toast shows the new size

#### Scenario: Reset the size
- **WHEN** the user presses Ctrl+0
- **THEN** the size returns to 100%

### Requirement: Always on top
The user SHALL be able to keep the main window above other windows, so it stays visible while they log in somewhere else.

#### Scenario: Always on top enabled
- **WHEN** the user turns on "always on top" and clicks into a browser
- **THEN** the main window stays visible above the browser

### Requirement: Window placement is remembered
The app SHALL restore the main window's last size, position and maximized state. A saved position that would put the title bar off every screen SHALL be ignored.

#### Scenario: Monitor unplugged
- **WHEN** the window was last on a monitor that is no longer connected
- **THEN** the window opens centered on an available screen at its saved size

### Requirement: Preferences are saved immediately and readable before unlock
Preferences SHALL contain no secrets and SHALL be stored unencrypted in the data folder, so they apply before the PIN is entered. Each change SHALL be saved at once. A damaged preferences file SHALL fall back to defaults without crashing.

#### Scenario: Theme on the PIN screen
- **WHEN** the user chose Dark and restarts the app
- **THEN** the PIN screen already uses the dark colors

#### Scenario: Damaged preferences file
- **WHEN** the preferences file contains invalid data
- **THEN** the app starts with default preferences
