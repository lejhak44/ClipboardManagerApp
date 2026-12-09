# Spec Delta

## MODIFIED Requirements

### Requirement: Secret values are masked on screen
Secret field values SHALL be shown as a fixed run of dots that does not reveal their length. Each secret field SHALL have a reveal/hide toggle, and revealed values SHALL be masked again when another preset is shown. In the main window, while auto-hide is on, a revealed value SHALL also be masked again once the auto-hide time has passed since it was revealed.

#### Scenario: Reveal a password
- **WHEN** the user clicks the reveal button of a secret field
- **THEN** the real value is shown until the user clicks the button again, switches preset, or the auto-hide time passes

#### Scenario: Revealed value hides by itself
- **WHEN** auto-hide is on with 30 seconds and the user reveals a secret field in the main window
- **THEN** the value is masked again 30 seconds later and the reveal button shows that it is hidden

#### Scenario: Revealing again starts a new countdown
- **WHEN** the user reveals a value, hides it by hand, and reveals it again
- **THEN** the value stays visible for the full auto-hide time counted from the second reveal

#### Scenario: Each field counts down on its own
- **WHEN** the user reveals one secret field and, some seconds later, a second one in the same preset
- **THEN** each value is masked when its own auto-hide time has passed

#### Scenario: Auto-hide turned off
- **WHEN** auto-hide is off and the user reveals a secret field
- **THEN** the value stays visible until the user clicks the button again or switches preset

#### Scenario: Copying does not affect the countdown
- **WHEN** the user copies a revealed secret field
- **THEN** the value is still masked when its auto-hide time passes

#### Scenario: Preset editor is not timed
- **WHEN** the user reveals a secret value in the preset editor
- **THEN** it stays visible until the user clicks the button again or closes the editor
