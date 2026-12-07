# in-app-help Specification

## Purpose

Gives every user a complete guide to the app inside the app itself, in their language and without unlocking, plus basic facts about the app (version, license, where data lives).

## Requirements

### Requirement: Guide content
The guide SHALL explain at least: getting started (creating the PIN and the first preset), managing presets, copying and every keyboard shortcut, security and privacy (what is protected, why secret fields skip clipboard history, and that a forgotten PIN can't be recovered), the settings, and troubleshooting.

#### Scenario: Looking up shortcuts
- **WHEN** the user reads the copying and shortcuts topic
- **THEN** it lists every keyboard shortcut the app supports and what each one does

#### Scenario: Looking up a forgotten PIN
- **WHEN** the user reads the security topic
- **THEN** it says that a forgotten PIN can only be handled by resetting the vault, which deletes all presets

### Requirement: Open Help from anywhere
Help SHALL open from a Help button in the main window, from F1 in every app window, from a link on the PIN screen, and from a Help item in the tray menu. Only one Help window SHALL exist; opening Help again SHALL bring it to the front.

#### Scenario: F1 on the PIN screen
- **WHEN** the PIN screen has focus and the user presses F1
- **THEN** the Help window opens

#### Scenario: Help already open
- **WHEN** the Help window is open behind another window and the user opens Help again
- **THEN** the same Help window comes to the front and no second one opens

### Requirement: Context-aware F1
F1 SHALL open Help on the topic that fits the window it was pressed in: the PIN screen opens security when unlocking and getting started when creating a PIN, the preset editor opens managing presets, and Settings opens the settings topic.

#### Scenario: F1 in the preset editor
- **WHEN** the user presses F1 in the preset editor
- **THEN** Help opens scrolled to the managing-presets topic

### Requirement: Help works without unlocking and offline
Opening and reading Help SHALL NOT require the master PIN or a network connection.

#### Scenario: Forgot PIN, before unlocking
- **WHEN** the vault is locked and the user opens Help from the PIN screen
- **THEN** the full guide is readable without entering a PIN

#### Scenario: No internet
- **WHEN** the PC is offline and the user opens Help
- **THEN** the complete guide is shown

### Requirement: Topic navigation
The Help window SHALL list the guide's topics in a table of contents. Choosing a topic SHALL scroll the guide to it.

#### Scenario: Jump to a topic
- **WHEN** the user clicks "Troubleshooting" in the table of contents
- **THEN** the guide scrolls to the troubleshooting topic

### Requirement: Guide in the active language
Help SHALL show the guide in the active language and SHALL switch to the new language while open when the language changes, keeping the selected topic. If a language has no guide, the English guide SHALL be shown.

#### Scenario: Switch language with Help open
- **WHEN** Help is open on the settings topic and the user switches from English to Filipino
- **THEN** the guide and its table of contents switch to Filipino and still show the settings topic

### Requirement: Welcome after creating the first vault
The first time a vault is created on a Windows account, Help SHALL open once on the getting-started topic. It SHALL NOT open automatically again, even after a vault reset.

#### Scenario: First vault
- **WHEN** a user creates their first vault
- **THEN** the main window opens and Help opens beside it on "Getting started"

#### Scenario: Vault reset later
- **WHEN** the same user later resets and re-creates the vault
- **THEN** Help does not open automatically

### Requirement: About information
Help SHALL show the app's version, its license, and a link to the project website that opens in the default browser. It SHALL show the data folder's location with a button that opens it in File Explorer, and list the open-source components the app includes, with their licenses.

#### Scenario: Open the data folder
- **WHEN** the user clicks the button next to the data folder location
- **THEN** File Explorer opens that folder

#### Scenario: Version shown
- **WHEN** the user opens Help in the app built from release 1.0.0
- **THEN** the About information shows version 1.0.0

### Requirement: Web links open in the browser
Links in the guide that point to web pages SHALL open in the default browser. Links of any other kind SHALL NOT be followed.

#### Scenario: Click a web link
- **WHEN** the user clicks a link to an https address in the guide
- **THEN** the default browser opens that address

### Requirement: Help follows theme and display size
The Help window SHALL use the active theme and display size, and SHALL update when either changes while it is open.

#### Scenario: Dark theme
- **WHEN** the theme is Dark and the user opens Help
- **THEN** the Help window and the guide text use the dark colors

### Requirement: Same guide in the app and in the repository
The guide shown in the app SHALL be the same text as the user guide published in the project repository for that language.

#### Scenario: Compare with GitHub
- **WHEN** a user reads the English guide in the repository and in the app of the same version
- **THEN** both contain the same topics and wording
