# Spec Delta

## Purpose

Lets every user run the app in a language they read comfortably, starting with English and Filipino, and switch languages at any time without losing their place.

## ADDED Requirements

### Requirement: Supported languages
The app SHALL offer English and Filipino. Each language SHALL be listed under its own name ("English", "Filipino"), whatever language is active.

#### Scenario: Language list while Filipino is active
- **WHEN** the active language is Filipino and the user opens the language choices
- **THEN** the choices read "English" and "Filipino", next to the automatic option

### Requirement: Automatic language follows Windows
When the language preference is Automatic (the default), the app SHALL use the offered language that matches the Windows display language, and English when none matches. With English and Filipino offered, Windows in Filipino gets Filipino and every other display language gets English.

#### Scenario: Windows in Filipino
- **WHEN** the preference is Automatic and the Windows display language is Filipino
- **THEN** the app starts in Filipino

#### Scenario: Windows in another language
- **WHEN** the preference is Automatic and the Windows display language is Japanese
- **THEN** the app starts in English

### Requirement: Choose the language
The user SHALL be able to choose Automatic, English or Filipino in Settings and in a Language submenu of the tray menu, which marks the active choice. The choice SHALL be saved at once and used on every later start, including on the PIN screen.

#### Scenario: Pick a language from the tray before unlocking
- **WHEN** the PIN screen is open and the user picks English in the tray Language submenu
- **THEN** the PIN screen switches to English, and the next app start also opens in English

### Requirement: Language changes apply immediately
Changing the language SHALL update every open window, the tray menu and all later messages without restarting the app. Text the user has typed and the current selection SHALL be kept.

#### Scenario: Switch while editing a preset
- **WHEN** the preset editor is open with unsaved changes and the user switches the language from the tray menu
- **THEN** the editor's labels and buttons change language and the typed name, notes and field values remain

### Requirement: All app text follows the active language
Every text the app provides SHALL appear in the active language: window titles, labels, buttons, tooltips, hints, toasts, dialogs, error messages, tray menu and tray notifications. Text the user entered (preset names, field labels, values, notes) SHALL never be translated.

#### Scenario: User data stays as typed
- **WHEN** a preset named "Trabaho" with a field labelled "Pangalan" is shown while the language is English
- **THEN** the preset name and field label are shown exactly as typed, and all surrounding app text is English

#### Scenario: Error messages
- **WHEN** the language is English and the user enters a wrong PIN
- **THEN** the error message is in English

### Requirement: Sample presets use the active language
The sample presets of a new vault SHALL be named in the language active when the vault is created. Changing the language later SHALL NOT rename them.

#### Scenario: Create a vault in Filipino
- **WHEN** the active language is Filipino and the user creates a new vault
- **THEN** the sample presets have Filipino names

### Requirement: English fallback for missing translations
If a text has no translation in the active language, the app SHALL show the English text instead of an empty space or an internal identifier.

#### Scenario: Partially translated language
- **WHEN** a language file lacks the translation of one message and that message is shown
- **THEN** the English version of the message appears

### Requirement: Unknown saved language
If the saved language is not one the app offers, for example after a language was removed, the app SHALL treat the preference as Automatic.

#### Scenario: Preferences name a removed language
- **WHEN** the preferences file names a language code the app does not support
- **THEN** the app starts in the language Automatic selects and Settings shows Automatic as chosen
