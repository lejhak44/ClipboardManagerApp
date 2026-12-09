## Purpose

Lets users keep longer, reusable text next to their logins and copy it ready to paste, with the parts that change filled in.

## ADDED Requirements

### Requirement: Text fields
The editor SHALL offer "+ Text", which adds a multi-line field that keeps line breaks. A Text field SHALL NOT be markable as secret. The main window SHALL show a short preview of long text.

#### Scenario: Save several lines
- **WHEN** the user types three lines in a Text field, saves and copies it
- **THEN** the pasted text has the same three lines

#### Scenario: Enter in a Text field
- **WHEN** the user presses Enter inside a Text field in the editor
- **THEN** a new line is added and the editor stays open

### Requirement: Date and time placeholders
When a Text field is copied, `{date}` SHALL be replaced by today's date and `{time}` by the current time, both in the Windows regional short format. Any other text in braces SHALL be copied unchanged.

#### Scenario: Dated note
- **WHEN** the user copies "Received on {date}"
- **THEN** the clipboard holds that sentence with today's date

#### Scenario: Code with braces
- **WHEN** a Text field contains `{ "id": 1 }`
- **THEN** it is copied unchanged

### Requirement: Ask before copying
For each distinct `{ask:Label}` in a Text field, the app SHALL ask for one value under that label before copying, and SHALL use it for every occurrence. Cancelling SHALL leave the clipboard unchanged. The answers SHALL NOT be saved.

#### Scenario: Client name used twice
- **WHEN** a text contains `{ask:Client}` twice and the user types "Acme"
- **THEN** one question is asked and both places read "Acme"

#### Scenario: Cancel
- **WHEN** the user cancels the question
- **THEN** nothing is copied

### Requirement: Copy all leaves out text fields
Where a "Copy all" action exists, it SHALL NOT include Text fields.

#### Scenario: Preset with details and a template
- **WHEN** the user chooses Copy all on a preset that has an account number and a Text field
- **THEN** only the account number line is copied
