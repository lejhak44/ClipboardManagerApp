# Spec Delta

## MODIFIED Requirements

### Requirement: Sample presets for a new vault
A newly created vault SHALL contain two generic sample presets that show how presets work: a work account (red) and a personal account (blue). Each SHALL have an empty Email field and an empty secret Password field. Sample presets SHALL NOT name any real company. Vaults that already exist SHALL NOT be changed.

#### Scenario: First unlock after creating a vault
- **WHEN** the user creates a vault and the main window opens
- **THEN** the two sample presets are listed, each with an empty Email field and an empty secret Password field

#### Scenario: Existing vault keeps its presets
- **WHEN** a user who already has a vault upgrades to this version and unlocks it
- **THEN** their presets are exactly as before and no sample presets are added
