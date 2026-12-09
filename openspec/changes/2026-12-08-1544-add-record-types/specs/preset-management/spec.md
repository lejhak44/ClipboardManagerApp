## ADDED Requirements

### Requirement: Start a new preset from a record type
The editor of a new preset SHALL offer these record types, with labels in the active language. Fields marked (hidden) SHALL be secret:

- Login (selected at first): Email, Password (hidden)
- Bank account: Bank, Account name, Account number, Branch
- Government IDs (PH): TIN (hidden), SSS (hidden), PhilHealth (hidden), Pag-IBIG (hidden)
- Company details: Registered name, TIN, Address, Contact person, Phone, Email
- Server / database: Host, Port, Database, Username, Password (hidden)

Choosing a type SHALL replace the fields only while every field value is still empty; otherwise it SHALL add the type's fields after the existing ones. The editor of an existing preset SHALL NOT offer record types. The fields SHALL stay editable like any other.

#### Scenario: Choose a type
- **WHEN** the user starts a new preset and chooses "Bank account" before typing any value
- **THEN** the fields are Bank, Account name, Account number and Branch

#### Scenario: Typed values are kept
- **WHEN** the user has typed a value and then chooses another type
- **THEN** the typed field stays and the type's fields are added after it

#### Scenario: Editing a saved preset
- **WHEN** the user edits an existing preset
- **THEN** no record types are offered
