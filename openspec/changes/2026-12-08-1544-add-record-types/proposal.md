## Why

Every new preset starts as a login (Email, Password). Office and business users also keep bank details, government numbers, company information and server connections, and type the same field labels each time. They often need to send a whole set of details at once.

## What Changes

- The editor of a new preset offers a starting set of fields: Login (default), Bank account, Government IDs (PH), Company details, Server / database.
- A "Copy all" button copies the preset's visible details as `Label: value` lines. Hidden values are left out.

## Capabilities

### New Capabilities

None.

### Modified Capabilities
- `preset-management`: new presets can start from a record type.
- `clipboard-copy`: copy all non-secret fields at once.

## Impact

- `PresetEditorWindow`, `MainWindow`, a small table of record types, strings in `en` and `fil`, user guide, README, CHANGELOG.
- The vault format does not change: a record type only fills in fields.
