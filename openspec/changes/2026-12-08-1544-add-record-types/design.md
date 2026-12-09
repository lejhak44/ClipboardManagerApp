## Context

`PresetEditorWindow` adds the two default fields for a new preset and already builds pill choices (groups) in code.

## Goals / Non-Goals

**Goals:** faster entry with no change to stored data.

**Non-Goals:** user-defined types; storing a preset's type; per-type icons, validation or formatting of numbers.

## Decisions

- **A static table** of (name key, fields as label key + secret flag) is the whole feature. A `Type` property on `Preset` was rejected: nothing would read it. The editor's default fields come from the Login entry, so they exist once.
- **Pills like the group choices**, shown only for a new preset.
- **Copy all as a pure method on `Preset`** returning the text (or empty), so it is tested without UI. It uses the non-secret clipboard path because it contains no secrets.
- **Government IDs start hidden** because they identify a person; the user can untick Hidden.

## Risks / Trade-offs

- The government set is specific to the Philippines → named "(PH)"; other countries can use custom fields.
