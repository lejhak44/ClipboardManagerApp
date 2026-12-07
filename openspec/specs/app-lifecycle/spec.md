# app-lifecycle Specification

## Purpose

Keeps a single copy of the app running quietly in the system tray, so saved logins are always one click away and the PIN is asked only once per session.

## Requirements

### Requirement: Single instance
Only one copy of the app SHALL run per Windows session. Launching it again SHALL bring the running copy to the front and exit.

#### Scenario: Second launch
- **WHEN** the user starts the app while it is already running
- **THEN** the existing window (main window or PIN screen) comes to the front and no second copy stays running

### Requirement: System tray icon and menu
While the app runs it SHALL show a tray icon. A left click SHALL open the app. The right-click menu SHALL offer at least: open the app, theme, display size, start with Windows, and exit.

#### Scenario: Left-click the tray icon
- **WHEN** the user left-clicks the tray icon
- **THEN** the main window opens, or the PIN screen if the vault has not been unlocked yet in this run

### Requirement: Hide to tray instead of closing
Closing or minimizing the main window or the PIN screen SHALL hide it to the tray and keep the app running. Esc in the main window SHALL do the same. The first time the app is ever hidden, a tray notification SHALL explain where it went.

#### Scenario: Close button on the main window
- **WHEN** the user clicks the window's close button
- **THEN** the window hides, the tray icon stays, and the vault stays unlocked

#### Scenario: First hide ever
- **WHEN** the app hides to the tray for the first time on this PC account
- **THEN** a tray notification says the app is still running and how to reopen it, and it is not shown again later

### Requirement: PIN asked once per run
After a successful unlock, reopening the app from the tray or a second launch SHALL show the main window directly until the app exits.

#### Scenario: Reopen from the tray after unlocking
- **WHEN** the user hides the unlocked app and opens it again from the tray
- **THEN** the main window opens without asking for the PIN

### Requirement: Start with Windows
The user SHALL be able to have the app start hidden in the tray when they sign in to Windows. This SHALL be turned on automatically when a vault is first created, and SHALL be switchable from Settings and the tray menu.

#### Scenario: Sign in with startup enabled
- **WHEN** startup is enabled and the user signs in to Windows
- **THEN** the app starts with only the tray icon visible

#### Scenario: App moved to another folder
- **WHEN** startup is enabled, the registered program path no longer exists, and the app is started from its new location
- **THEN** the startup entry is updated to point to the new location

### Requirement: Exit the app
The tray menu SHALL have an Exit item that fully quits the app. On exit, and when Windows signs out or shuts down, the app SHALL save the main window's placement and remove its tray icon.

#### Scenario: Exit from the tray
- **WHEN** the user chooses Exit in the tray menu
- **THEN** the app closes, the tray icon disappears, and the next launch asks for the PIN
