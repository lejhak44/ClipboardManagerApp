## Why

Office work repeats longer text too: email replies, billing notes, SQL queries, command lines. Field values are single-line only, and anything that changes each time, such as a date or a client name, has to be edited after pasting.

## What Changes

- A "+ Text" field holds multi-line text.
- Text fields can contain `{date}`, `{time}` and `{ask:Client name}`, filled in at the moment of copying.
- Other fields are copied exactly as before; braces in passwords and existing values are never touched.

## Capabilities

### New Capabilities
- `text-snippets`: multi-line text fields with placeholders filled at copy time.

### Modified Capabilities
- `clipboard-copy`: a Text field is copied with its placeholders filled.

## Impact

- `CredentialField` (new multi-line flag, off for existing data), preset editor, main window field cards, a small prompt window, a text-filling function.
- Strings in `en` and `fil`, user guide, README, CHANGELOG. No new dependency.
- If `2026-12-08-1543-add-quick-paste` or `2026-12-08-1544-add-record-types` are done first, the shared copy step and Copy all follow the same rules.
