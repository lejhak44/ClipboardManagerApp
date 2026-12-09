## ADDED Requirements

### Requirement: Copy all visible details
The selected preset SHALL offer "Copy all", which puts every non-secret field that has a value on the clipboard, one `Label: value` line each, in field order. Secret fields SHALL never be included. The confirmation SHALL say when hidden fields were left out.

#### Scenario: Send bank details
- **WHEN** the user chooses Copy all on a preset with Bank, Account name and Account number filled in
- **THEN** the clipboard holds three `Label: value` lines in that order

#### Scenario: Preset with a password
- **WHEN** the preset has an email and a secret password
- **THEN** only the email line is copied and the toast says hidden fields were left out

#### Scenario: Nothing to copy
- **WHEN** the preset has no non-secret field with a value
- **THEN** the clipboard is unchanged and a toast says there is nothing to copy
