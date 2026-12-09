# Spec Delta

## Purpose

Keeps a readable, encrypted record of every add, update and delete of presets, groups and preferences, so the user can see what changed and when without the record ever exposing a secret value.

## ADDED Requirements

### Requirement: Preset changes are recorded
Creating, editing and deleting a preset SHALL each add one audit entry with the date and time, the preset's name and the action. An edit entry SHALL list each change: name, color, notes, group, and fields added, removed or reordered, plus field label, value and hidden flag changes. An edit that changes nothing SHALL add no entry.

#### Scenario: Preset created
- **WHEN** the user saves a new preset "Test Machine" with field "Address" = "192.0.2.10"
- **THEN** the log has a "Preset created" entry for "Test Machine" that lists the field "Address" with its value

#### Scenario: Field value edited
- **WHEN** the user edits "Address" from "192.0.2.10" to "192.0.2.20" and saves
- **THEN** the log has a "Preset edited" entry showing "Address: 192.0.2.10 → 192.0.2.20"

#### Scenario: Preset moved to another group
- **WHEN** the user changes a preset's group from "Work" to "Remote Desktop" in the editor and saves
- **THEN** the edit entry shows "Group: Work → Remote Desktop"

#### Scenario: Saved without changes
- **WHEN** the user opens the editor and saves without changing anything
- **THEN** no entry is added

#### Scenario: Preset deleted
- **WHEN** the user deletes a preset
- **THEN** the log has a "Preset deleted" entry with the preset's name, group and fields as they were

### Requirement: Secret values are never recorded
No audit entry SHALL contain the value of a field that is hidden before or after the change. Such a change SHALL be recorded only as the value having changed. A created or deleted preset SHALL list a hidden field's label without its value.

#### Scenario: Password changed
- **WHEN** the user changes the value of the hidden field "Password" and saves
- **THEN** the edit entry says "Password: value changed" and neither the old nor the new password appears anywhere in the log

#### Scenario: Field made hidden
- **WHEN** the user marks the non-hidden field "PIN" with value "1234" as hidden and saves
- **THEN** the edit entry says "PIN: now hidden" and "1234" does not appear in that entry

#### Scenario: Hidden field made visible with a new value
- **WHEN** the user unmarks a hidden field and changes its value in the same save
- **THEN** the entry says the field is no longer hidden and its value changed, without the old or new value

### Requirement: Group changes are recorded
Creating, renaming and deleting a group SHALL each add an audit entry. A rename entry SHALL show the old and new name. A delete entry SHALL name the presets that were left without a group.

#### Scenario: Group renamed
- **WHEN** the user renames the group "Work" to "Work Servers"
- **THEN** the log has a "Group renamed" entry showing "Work → Work Servers"

#### Scenario: Group with presets deleted
- **WHEN** the user deletes the group "Remote Desktop" that holds "Test Machine"
- **THEN** the log has a "Group deleted" entry that names "Test Machine" as left without a group

### Requirement: Preference changes are recorded
A change to theme, language, display size, always on top, start with Windows, auto-hide of revealed values, its seconds, or the audit log retention SHALL add an entry with the old and new value. A change made before the vault is unlocked SHALL be recorded once it is unlocked. Window positions, sizes, column widths and selections SHALL NOT be recorded.

#### Scenario: Theme changed in Settings
- **WHEN** the user switches the theme from Auto to Dark
- **THEN** the log has a "Setting changed" entry showing "Theme: Auto → Dark"

#### Scenario: Size changed from the tray before unlocking
- **WHEN** the user changes the display size from the tray menu while the PIN screen is showing, then unlocks
- **THEN** the log has an entry for that size change with the time it was made

#### Scenario: Window moved
- **WHEN** the user moves or resizes a window or a column
- **THEN** no entry is added

#### Scenario: App exits before unlocking
- **WHEN** the user changes the theme from the tray menu and exits without unlocking
- **THEN** the theme change is not recorded

### Requirement: Vault events are recorded
Creating the vault and changing the master PIN SHALL each add an audit entry. No entry SHALL contain a PIN.

#### Scenario: PIN changed
- **WHEN** the user changes the master PIN
- **THEN** the log has a "Master PIN changed" entry, and neither PIN appears in it

### Requirement: Audit log is encrypted at rest
The audit log SHALL be stored only in encrypted form, in its own file in the data folder, readable only with the current master PIN on the same Windows account, like the vault.

#### Scenario: Log file opened in an editor
- **WHEN** the audit log file is opened in a text or hex editor
- **THEN** no preset name, group name, field label, value or setting name is readable

### Requirement: Audit log problems never block the vault
A missing, unreadable or damaged audit log SHALL NOT stop the vault from opening or being saved. A damaged log SHALL be kept aside under a new name and a new log started, and the user SHALL be told once. If an entry can't be written, the change SHALL still be saved and a toast SHALL say the audit log could not be updated.

#### Scenario: Damaged log at unlock
- **WHEN** the audit log file is damaged and the user unlocks with the correct PIN
- **THEN** the main window opens, the damaged file is kept with a new name, a new log is started, and a message says so

#### Scenario: Log can't be written
- **WHEN** writing the audit log fails while the user saves a preset
- **THEN** the preset is saved and a toast says the audit log could not be updated

### Requirement: Retention of audit entries
Settings SHALL offer a number box for how many days audit entries are kept: whole numbers from 30 to 3650, 365 by default, with the same input rules as the other number boxes in Settings. Entries older than that SHALL be removed at unlock and whenever the log is saved.

#### Scenario: Old entries removed
- **WHEN** retention is 365 days and the log holds an entry from 400 days ago
- **THEN** that entry is gone after the next unlock

#### Scenario: Retention shortened
- **WHEN** the user lowers retention from 365 to 30 days
- **THEN** entries older than 30 days are removed, and the change itself is recorded

### Requirement: Audit log viewer
The Audit log window SHALL list entries newest first with the local date and time, kind, item name and a one-line summary. Selecting an entry SHALL show all its changes, one per line. The window SHALL offer a search over names and details and a filter by kind: all, presets, groups, settings, security. It SHALL be opened from Settings and SHALL be read only.

#### Scenario: Open the log
- **WHEN** the user clicks "Audit log" in Settings
- **THEN** the Audit log window opens with the newest entry at the top

#### Scenario: Read the details
- **WHEN** the user selects a "Preset edited" entry
- **THEN** every change in it is shown, such as "Address: 192.0.2.10 → 192.0.2.20"

#### Scenario: Filter and search
- **WHEN** the user picks the "Settings" filter and types "theme"
- **THEN** only preference entries that mention the theme are listed

#### Scenario: Empty log
- **WHEN** the log has no entries matching the filter and search
- **THEN** the window says there is nothing to show

### Requirement: History of one preset or group
Right-clicking a preset in the preset list or a group in the side menu SHALL offer History, which opens the Audit log showing only entries about that item, including entries made under earlier names and a group delete that affected the preset. The window SHALL say which item it is filtered to and SHALL let the user clear that filter.

#### Scenario: History of a renamed preset
- **WHEN** a preset was created as "Test PC", renamed to "Test Machine", and the user chooses History on it
- **THEN** both the create and the rename entries are listed

#### Scenario: Clear the item filter
- **WHEN** the Audit log is showing the history of one preset and the user clears the item filter
- **THEN** all entries are listed

### Requirement: Audit log follows the language
Action names, setting names and labels in the Audit log SHALL be shown in the current app language, including for entries written while another language was active. Item names and field values SHALL be shown as they were recorded.

#### Scenario: Switch language with the log open
- **WHEN** the Audit log is open and the user switches from English to Filipino
- **THEN** action names, setting names and labels switch to Filipino and preset names stay unchanged
