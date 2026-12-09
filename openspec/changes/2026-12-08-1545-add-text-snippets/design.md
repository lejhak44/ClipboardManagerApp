## Context

`CredentialField` is label, value and secret flag. The editor's Save button is the default button, so Enter saves from any single-line box.

## Goals / Non-Goals

**Goals:** snippets without a second kind of record.

**Non-Goals:** rich text; custom date formats; saved or suggested answers; searching inside values; text expansion while typing in other apps.

## Decisions

- **A flag on `CredentialField`** (`IsMultiline`) instead of a Snippet entity: groups, search, colors, shortcuts and backup keep working. Missing in old vaults means off.
- **Placeholders only in Text fields.** No existing value changes meaning, and no password can be altered.
- **Only three exact placeholders**; everything else is literal, so code and JSON need no escaping.
- **A pure function** lists the `ask` labels in a text and fills it, given the time and answers. The prompt window is called from the shared copy step so every place that copies behaves the same.
- **Preview with a line limit** in the existing field card.

## Risks / Trade-offs

- An older app version opening the vault drops the flag when it saves → the text itself is kept; noted in CHANGELOG.
- A literal `{date}` cannot be written in a Text field → accepted until someone needs it.
