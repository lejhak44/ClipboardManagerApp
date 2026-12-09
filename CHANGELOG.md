# Changelog

All notable changes to this project are listed here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and the project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - Unreleased

The first public release.

### Added

- Presets: named groups of login fields (for example Email and Password), with a color, notes, and fields that can be marked secret.
- Groups: sort presets into named groups and browse them from a side menu with a preset count per group.
- Resizable side menu and preset list. Their widths and the position of every window are remembered, and so are the
  size and maximized state of the main window, Help and the preset editor.
- One-click copy for every field, and Ctrl+1 … Ctrl+9 for the first nine fields of the selected preset.
- Copy all: the selected preset (Ctrl+Shift+C) or every preset of a group as plain text, with hidden fields left out.
- Encrypted vault protected by a master PIN: AES-256-GCM, a key derived with PBKDF2-HMAC-SHA256 (600,000 iterations), wrapped with Windows DPAPI.
- Secret values are masked until revealed, and their copies are kept out of Windows clipboard history and cloud clipboard.
  A revealed value is masked again by itself after 30 seconds; the time (5 to 300 seconds) and the feature itself can
  be changed in Settings.
- Settings grouped into Appearance, Window, and Privacy and security, and scrollable when taller than the screen.
- Brief lock of the PIN screen after 5 wrong PINs, PIN change, and a reset for a forgotten PIN.
- Audit log of changes to presets, groups and settings, and of vault events, with the old and new value of each change.
  Values of hidden fields are never recorded. The log is encrypted in `audit.dat` with a key kept in the vault, can be
  searched and filtered, and shows the history of one preset or group from its right-click menu. Entries are kept for
  365 days by default (30 to 3650, in Settings). Downgrade note: an older build drops the log's key from the vault the
  next time it saves, so after upgrading again the old log can't be read. It is then kept aside as
  `audit.dat.damaged-<date>` and a new log is started.
- Search by preset name or notes (Ctrl+F).
- System tray icon with quick settings, hide to tray, single instance, and start with Windows.
- Light, dark and automatic theme, five display sizes, and always on top.
- English and Filipino user interface. *Automatic* (the default) follows the Windows display language, and the language
  can be changed at any time in Settings or the tray menu, even on the PIN screen, without restarting.
- Built-in Help with a complete user guide in English and Filipino. It opens with F1 (on the topic that fits the current
  window), the Help button, the tray menu, or the PIN screen's "How does this work?" link, and works before unlocking
  and offline. It opens once by itself after the first vault is created. The same guide is in `docs/user-guide/`.
- About page in Help: version, license, project website, the data folder with an "Open folder" button, and the
  licenses of the bundled open-source components (`THIRD-PARTY-NOTICES.md`).
- Self-contained single-file `.exe` for Windows x64 on GitHub Releases, with a SHA-256 checksum.
- README with screenshots, contributing guide, security policy and threat model, code of conduct, and issue and pull
  request templates.
- Automated tests and continuous integration.

### Changed

- New vaults start with two generic sample presets, "Work account" and "Personal account".
  Vaults created by earlier private builds are not changed.
- Earlier private builds were in Tagalog only. The app now starts in English unless Windows is set to Filipino.
  To keep Filipino, choose it in **Settings → Language** or in the tray menu under **Language**.

[Unreleased]: https://github.com/lejhak44/ClipboardManagerApp/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/lejhak44/ClipboardManagerApp/releases/tag/v1.0.0
