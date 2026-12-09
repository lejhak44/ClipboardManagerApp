# Design

## Context

- `VaultService` encrypts `VaultData` as JSON with AES-GCM under a key derived from the PIN (PBKDF2, 600k iterations, random salt), and then wraps the result with DPAPI (CurrentUser). `ChangePin` makes a new salt and key. `Reset` deletes `vault.dat`.
- All preset and group changes go through `MainWindow`. `NewPreset`, `EditSelected` and `DeletePreset_Click` replace objects in `_presets` and call `Persist()`. The editor returns a *new* `Preset`, so the old one is still at hand for comparison. Group create, rename and delete also live in `MainWindow`, using `VaultData.DeleteGroup`.
- All preference changes go through `App` setters (`SetTheme`, `SetLanguage`, `SetUiScale`, `SetAlwaysOnTop`, `SetStartWithWindows`, and the auto-hide setters from `2026-12-09-0802`). The tray menu calls the same setters, including before unlock.
- `CredentialField` has no identity. Fields are matched only by their position in the list, while the editor can add, remove and reorder them.
- UI state such as window placements, column widths and last selection is saved through `App.Settings.Save()` from many places. These saves must not be audited.

## Goals / Non-Goals

**Goals:**
- One place that turns "before/after" into audit changes, unit-tested, with the no-secret rule enforced there.
- A log that is as private as the vault and can never cost the user their vault.
- Entries stored as language-neutral codes, so the viewer can show them in the current language.

**Non-Goals:**
- Restore or undo from history.
- Tamper evidence such as hash chains or signing. The user owns the machine and can delete the file anyway. This is a record for the user, not a forensic log.
- Recording unlock attempts, copies, reveals or searches. These are reads, not changes.
- Exporting the log.

## Decisions

### 1. Fields get a stable `Id`
`CredentialField.Id` (`Guid`, initialized to `Guid.NewGuid()`) is stored in the vault. `EditableField` carries it through the editor, so the editor's result keeps each field's id. Vaults saved before this change have no ids: each load assigns new ones, and they become permanent at the next save. This is harmless, because a diff only ever compares the old and new objects of one edit in one session.
- Alternative considered: matching by label, then by position. Rejected because renaming a label and reordering in the same edit would produce wrong "removed/added" pairs.

### 2. Pure `AuditDiff`
`AuditDiff.ComparePresets(Preset old, Preset @new, Func<Guid?, string?> groupName)` returns `IReadOnlyList<AuditChange>`. `AuditDiff.Snapshot(Preset)` describes a created or deleted preset. Rules:
- Name, color, notes and group: old → new values. Notes are recorded in full, because they are not secret by definition.
- Fields matched by `Id`: added, removed, label changed, value changed, hidden flag changed, and one "fields reordered" change when the order of the remaining ids differs.
- **No-secret rule**: if a field is hidden in the old *or* the new version, no value is copied into the change. Value changes become `ValueChanged` with null old and new, and the hidden flag change is recorded on its own. `Snapshot` lists hidden fields by label only.
- An empty result means no entry is written (spec: "Saved without changes").

### 3. Entry model with codes, not text
```text
AuditEntry  { Id, AtUtc (DateTimeOffset), Kind (Preset|Group|Setting|Security),
              Action (Created|Edited|Deleted|Renamed|Changed|VaultCreated|PinChanged),
              TargetId (Guid?), TargetName (string), RelatedIds (Guid[]), Changes (AuditChange[]) }
AuditChange { What (code, e.g. Name|Color|Notes|Group|FieldAdded|FieldRemoved|FieldLabel|FieldValue|FieldHidden|FieldsReordered|Setting),
              Subject (field label or setting key), Old (string?), New (string?) }
```
Setting values are stored in invariant form (enum names, `1.15`, `fil`, `true`) and rendered with `Loc` when shown. Item names and field values are stored as written (spec: "Audit log follows the language"). A group delete stores the affected presets' ids in `RelatedIds`, and their names in the changes.

### 4. Encryption with a random key stored in the vault
`VaultData` gets `AuditKey` (32 random bytes, Base64), created on vault creation, or at first unlock of an older vault followed by a vault save. `audit.dat` uses the vault's layout without salt: `"CMA1" | nonce(12) | tag(16) | AES-GCM(JSON of entries)`, wrapped with DPAPI CurrentUser and its own entropy string.
- Why a stored random key instead of deriving one from the PIN: changing the PIN re-encrypts only the vault (which holds the key). The log is untouched, so a crash between the two writes can't leave a log that no PIN opens. The old PIN can't open the vault, so it can't reach the key either (spec scenario).
- Why not inside `vault.dat`: the vault would grow and be fully rewritten with the log on every change, and a damaged log would mean a damaged vault (user's choice: separate file).
- `VaultService` stays as it is. A small `SealedFile` helper (seal/open, temp file + move) serves the audit file only, so this change carries no risk to vault encryption.

### 5. `AuditService` lifecycle
- `Record(AuditEntry)`: while locked, entries wait in an in-memory queue (spec: changes before unlock are recorded after unlock; lost if the app exits first). When unlocked, the entry is appended and the file is saved at once.
- `Open(byte[] key)` after unlock: load, apply retention, append queued entries, save. Wrong key or damaged data → rename to `audit.dat.damaged-yyyyMMdd-HHmmss`, start an empty log, and report it once through a returned status that `App` turns into a message.
- `Close()` on lock or exit clears the key and the entries from memory.
- Order: the data change is saved first and the audit record second. A failed audit write returns false and `MainWindow` shows the "audit log not updated" toast. The user's data is never rolled back because of the log.
- Whole-file rewrite on each entry: with retention, the log stays small, so there is no need for an append-only format.

### 6. Preference hooks in `App` setters, with coalescing
Each audited setter reads the old value, returns early if it is unchanged, and records a `Setting/Changed` entry. Ctrl+mouse wheel can fire many size changes in a second, so `AuditService` merges a new setting entry into the previous one when both are for the same setting within 10 seconds. It keeps the first old value and the latest new value, and drops the entry if they end up equal. The merge is a pure function and is unit-tested. UI-state saves don't go through these setters, so they are never seen.

### 7. Viewer
- `AuditLogWindow` (non-modal, one instance, placement remembered through `WindowPlacementService`): a toolbar with a search box and a kind filter, a `ListBox` of entries (time, kind icon, name, summary), and a details pane listing the selected entry's changes. Text is built by an `AuditText` formatter from codes and `Loc`, and rebuilt on `LocalizationService.LanguageChanged`.
- Item filter: `Show(Guid? itemId, string itemName)`. It matches `TargetId == id || RelatedIds.Contains(id)`, which includes earlier names. A banner "History of: X ✕" clears it.
- It opens from a "📜 Audit log" button under Privacy and security in Settings, and from "🕘 History" context menus on preset list items and on group entries. "All presets" has no History.

### 8. Retention preference
`AppSettings.AuditRetentionDays` (clamped 30–3650, default 365) uses the same number box behavior as the auto-hide seconds (`2026-12-09-0802`, design decision 4). Retention is applied at `Open` and on every save, and immediately when the setting is lowered.

## Risks / Trade-offs

- [Downgrading to an older build drops `AuditKey` from the vault on its next save, so the log becomes unreadable] → On the next upgrade the log is treated as damaged: kept aside, a new log is started, and the user is told. Note this in the changelog.
- [The audit file write fails, so a change goes unrecorded] → A toast tells the user. Data is never lost for the log's sake.
- [Notes and non-secret values in the log may still be sensitive] → The log is encrypted like the vault, and the user guide says the log keeps old values of non-hidden fields for up to the retention period.
- [Field ids are added to the vault format] → The change is additive JSON, and older builds ignore the property. Covered by a load test of an old-format vault.
- [The viewer gets slow with many entries] → Retention bounds the size. Use a virtualizing `ListBox`.
- [The 10-second coalescing hides intermediate setting values] → It only merges the same setting, and the user's real intent (start → end value) is kept.

## Migration Plan

Additive only. On first unlock after upgrading, an `AuditKey` is created and saved in the vault, fields get ids, and an empty log is started. Nothing is recorded for changes made before the upgrade. Rollback means reverting the commits. Older builds ignore `AuditKey`, field ids and `audit.dat`.

## Open Questions

- Should the viewer show a small "N entries, oldest from <date>" footer? This is cosmetic and can be decided during implementation without changing the specs.
