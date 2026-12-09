## Context

`App` holds one `VaultService` and one `MainWindow`. The window keeps its own copy of the preset list and cancels its close unless the app is exiting. `VaultService.Lock()` already wipes the key and drops the data, and `Persist()` does nothing while locked. See proposal.md for motivation.

## Goals / Non-Goals

**Goals:** lock, clear and back up using only what .NET and Windows provide, and reuse the existing encryption code.

**Non-Goals:** wiping managed strings from memory; plaintext or CSV export; scheduled or automatic backups; overwriting presets on restore; team sharing or sync.

## Decisions

- **One lock path in `App`.** `App.Lock()` closes dialogs owned by the main window (deepest first), closes and discards `_main`, clears a pending secret from the clipboard, calls `Vault.Lock()`, then shows the PIN screen only if a window was visible. Discarding the window is simpler and safer than emptying its controls. `OnClosing` needs a "locking" exception beside `IsExiting`.
- **Idle time from `GetLastInputInfo`**, polled by a `DispatcherTimer` every few seconds. WPF input events were rejected: they only see input inside this app. The decision `idle >= limit` is a pure function so it can be tested.
- **Windows lock and sleep from `SystemEvents`** (`SessionSwitch`, `PowerModeChanged`). Handlers are static events, so they are removed on exit.
- **Clipboard ownership by `GetClipboardSequenceNumber`.** Remember the number after a secret copy and clear only if it is unchanged. This avoids keeping the secret around to compare. A new secret copy restarts the timer. The logic lives in `ClipboardService`.
- **Settings live in `VaultData`**, not `settings.json`: they matter only while unlocked, and a plain file could be edited to switch protection off. Missing values in old vaults take the defaults.
- **Backup format** `CMB1 | salt | nonce | tag | AES-GCM(JSON of presets and groups)`, PBKDF2-SHA256 with the vault's iteration count, no DPAPI. Extract the seal and open steps from `VaultService.Save`/`TryUnlock` so both formats share them; only the magic bytes and the DPAPI wrap differ.
- **Longer password for backups (8, not 4)** and the PIN check before export: the file has no Windows account binding, so it can be attacked offline, and an unlocked PC must not be enough to take everything.
- **Merge by preset id, groups by id then name**, as a method on `VaultData`, tested without UI.

## Risks / Trade-offs

- A modal message box may still be open when the lock happens → closing its owner dismisses it, and the guarded `Persist()` makes any follow-up a no-op. Verify by hand for delete preset and delete group.
- Losing unsaved edits on lock → intended; stated in the guide.
- Clipboard tools that ignore the exclusion formats may already have copied the secret → documented in SECURITY.md as before.
- Forgotten backup password → the backup is useless; the export dialog says so.
