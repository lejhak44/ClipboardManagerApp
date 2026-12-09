## ADDED Requirements

### Requirement: Secret values are cleared from the clipboard
After a secret field is copied, the app SHALL empty the clipboard after the chosen delay, and also when the vault locks or the app exits, but only if the clipboard has not changed since that copy. The user SHALL be able to choose off, 15, 30 or 60 seconds in Settings. The default SHALL be 30 seconds. Non-secret values SHALL NOT be cleared. The confirmation of a secret copy SHALL say when it will be cleared.

#### Scenario: Password left on the clipboard
- **WHEN** the user copies a secret field with the default choice and copies nothing else for 30 seconds
- **THEN** the clipboard is empty

#### Scenario: Something else was copied
- **WHEN** the user copies a secret field and then copies other text in another app before the delay ends
- **THEN** that other text stays on the clipboard

#### Scenario: Exit before the delay ends
- **WHEN** the user copies a secret field and exits the app right away
- **THEN** the clipboard is emptied on exit
