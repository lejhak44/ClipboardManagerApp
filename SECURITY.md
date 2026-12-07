# Security policy

Clipboard Manager stores logins, so security reports are welcome and taken seriously.

## Supported versions

Only the latest release gets security fixes.

| Version | Supported |
| --- | --- |
| Latest release | Yes |
| Older releases | No. Please update. |

## Reporting a vulnerability

**Please don't open a public issue for a security problem.**

Report it privately through GitHub instead:

1. Open the repository's **Security** tab.
2. Click **Report a vulnerability**.
3. Describe the problem, the version you used, how to reproduce it, and what an attacker could do with it.

This is a personal project maintained in spare time. You can expect a first reply within about a week.
Once the problem is fixed and released, you will be credited in the release notes, unless you prefer not to be.

## Threat model

This section describes honestly what the app protects and what it doesn't, so you can decide whether it fits your needs.

### How your data is stored

- Presets are stored in `vault.dat` in `%APPDATA%\ClipboardManager` (or the folder in `CLIPBOARDMANAGER_DATA_DIR`).
- The vault is encrypted with **AES-256-GCM**. The key is derived from your master PIN with
  **PBKDF2-HMAC-SHA256** (600,000 iterations) and a random 16-byte salt. Every save uses a fresh random nonce.
- The encrypted vault is then wrapped with **Windows DPAPI** (current-user scope), which ties the file to your Windows account.
- Your PIN itself is never stored. A wrong PIN is detected because decryption fails its authentication check.
- Changing the PIN generates a new salt and re-encrypts the vault.
- Saves are written to a temporary file first and then swapped in, so a crash or power loss during a save doesn't corrupt the vault.
- `settings.json` (same folder) is **not** encrypted. It holds only preferences: theme, display size, window position,
  and the ID of the last selected preset. It never holds field values.

### What it protects against

- **Someone who gets a copy of `vault.dat`**, for example from a backup, a synced folder or a stolen disk.
  They need both your Windows account and your PIN to read it.
- **Other Windows users on the same PC.** DPAPI stops them from unwrapping the file.
- **Secrets showing up in clipboard history.** Values of fields marked secret are copied with the Windows flags that keep
  them out of clipboard history (Win+V) and cloud clipboard sync, and that ask clipboard monitors to ignore them.
- **Shoulder surfing.** Secret values are shown as dots until you choose to reveal them.
- **Guessing the PIN in the app.** After 5 wrong PINs, the PIN screen locks for 30 seconds.

### What it doesn't protect against

- **Malware running as you.** A program running under your account can read the app's memory, read the clipboard
  or record your keystrokes. No password tool can fully defend against this.
- **Someone using your unlocked PC.** You enter the PIN once per run. After that, the window opens from the tray
  without asking again until you exit the app. There is no auto-lock yet. Lock Windows (Win+L) when you step away.
- **Offline guessing by someone who has your Windows account.** That person can unwrap the DPAPI layer and try PINs
  outside the app, where the 30-second lockout doesn't apply. PBKDF2 makes each guess slow, but a short PIN has few
  combinations. **Use a longer PIN or a passphrase** (any characters are allowed, at least 4).
- **The clipboard after you copy.** A copied value stays on the clipboard until something else is copied, and any
  running app can read the current clipboard. Some third-party clipboard tools may ignore the "don't record" flags.
- **A forgotten PIN.** There is no recovery and no back door. "Forgot PIN" deletes the vault so you can start over.
- **Decrypted data in memory.** While the app runs, your presets are in memory in readable form, because .NET strings
  can't be reliably wiped. The encryption key is wiped when the app exits.
