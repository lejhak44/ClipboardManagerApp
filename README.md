# Clipboard Manager

[![CI](https://github.com/lejhak44/ClipboardManagerApp/actions/workflows/ci.yml/badge.svg)](https://github.com/lejhak44/ClipboardManagerApp/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
![Platform: Windows 10/11](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D6)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)

A small Windows tray app that keeps the logins you type every day (emails, usernames, passwords, account numbers)
in an encrypted vault, and copies any of them with one click or a keyboard shortcut.

Keep your logins in **presets**, such as "Work account" or "Bank", open the app from the tray, and press
**Ctrl+1** to copy the email, **Ctrl+2** to copy the password, and so on. Passwords are hidden on screen and kept out
of Windows clipboard history.

![The main window: a side menu of groups, the list of presets, and the fields of the selected preset with Copy buttons](docs/images/main-light.png)

## Features

- **One-click copy.** Every field has a Copy button, and the first nine fields of a preset copy with **Ctrl+1 … Ctrl+9**.
- **Encrypted vault.** Everything is protected by a master PIN, encrypted with AES-256-GCM, and tied to your Windows account.
- **Private passwords.** Secret fields are masked until you reveal them, and their copies skip Windows clipboard history (Win+V) and cloud clipboard sync.
- **Lives in the tray.** Starts with Windows, stays out of the way, and opens with a click on the tray icon.
- **Groups.** Sort presets into groups such as Work or Banking and pick one from the side menu.
- **Search.** Find a preset by name or notes with **Ctrl+F**.
- **English and Filipino.** Switch at any time from Settings or the tray menu. Every open window changes at once.
- **Built-in help.** A full user guide opens with **F1** or the Help button, in your language, even before you enter your PIN.
- **Comfortable to use.** Light, dark or automatic theme, five display sizes, an "always on top" option, and the window remembers where you left it.
- **No account, no cloud, no telemetry.** Your data never leaves your PC.

## Screenshots

| Dark theme | Preset editor |
| --- | --- |
| ![The main window in the dark theme](docs/images/main-dark.png) | ![The preset editor: name, group, color, notes and fields, with password fields marked Hidden](docs/images/preset-editor.png) |
| **PIN screen** | **Built-in help** |
| ![The PIN screen asking for the master PIN, with links to reset the vault and to Help](docs/images/pin-screen.png) | ![The Help window showing the keyboard shortcuts topic, with a table of contents on the left](docs/images/help.png) |

## Download

1. Open the [Releases page](https://github.com/lejhak44/ClipboardManagerApp/releases/latest) and download
   `ClipboardManager-<version>-win-x64.exe` and the matching `.sha256` file.
2. *(Recommended)* Check that the download wasn't altered. In PowerShell, in the download folder:

   ```powershell
   Get-FileHash .\ClipboardManager-1.0.0-win-x64.exe -Algorithm SHA256
   Get-Content .\ClipboardManager-1.0.0-win-x64.exe.sha256
   ```

   The two hashes must be the same (letter case doesn't matter).
3. Move the `.exe` to a folder you'll keep, for example `%LOCALAPPDATA%\Programs\ClipboardManager`, and double-click it.
   There is no installer: the app is one self-contained file and doesn't need .NET installed.

> **"Windows protected your PC"?** The `.exe` isn't code-signed (certificates cost money), so Microsoft Defender SmartScreen
> warns about it the first time. Click **More info → Run anyway**. If you'd rather not, [build it from source](#build-from-source).

**Uninstalling:** turn off *Start with Windows* in Settings, exit the app from its tray menu, and delete the `.exe`.
To also delete your data, delete the `%APPDATA%\ClipboardManager` folder.

## Quick start

1. **Create a master PIN** (at least 4 characters, and longer is safer). It protects all your presets.
   **There is no way to recover a forgotten PIN.** The only way out is to reset the vault, which deletes everything.
2. The vault starts with two sample presets. Select one and press **Edit** (Ctrl+E) to fill in your details,
   or add your own with **New preset** (Ctrl+N).
3. Select a preset, then click **Copy** next to a field or press **Ctrl+1 … Ctrl+9**. Paste it wherever you need it.
4. Closing the window hides it to the tray, and the app keeps running. To quit, right-click the tray icon and choose exit.

Press **F1** in any window for help on what you are doing.

### Keyboard shortcuts

| Keys | Action |
| --- | --- |
| Ctrl+1 … Ctrl+9 | Copy field 1 … 9 of the selected preset |
| Ctrl+F | Search presets |
| Esc | Clear the search, or hide the window to the tray |
| Ctrl+N | New preset |
| Ctrl+E (or double-click) | Edit the selected preset |
| Ctrl+Plus / Ctrl+Minus / Ctrl+0 | Bigger / smaller / normal display size (Ctrl+mouse wheel also works) |
| F1 | Help, on the topic that fits the current window (works in every window) |

## User guide

The complete user guide is built into the app: press **F1**, click **Help**, or choose **Help** in the tray menu.
You can also read it here: [English](docs/user-guide/en.md) · [Filipino](docs/user-guide/fil.md).

## Languages

The app is available in **English** and **Filipino**.

- **Automatic** (the default) follows the Windows display language: Filipino if Windows is in Filipino, English otherwise.
- To choose a language yourself, open **Settings → Language**, or right-click the tray icon and pick **Language**.
  You can do this even on the PIN screen. The change applies right away, keeps what you typed, and is remembered.
- The **Yes** and **No** buttons of confirmation dialogs (for example when deleting a preset) are drawn by Windows,
  so they stay in the Windows display language.

Want the app in your language? See [Translating](CONTRIBUTING.md#translating).

## Security

In short: the vault file is encrypted with a key derived from your PIN (PBKDF2-HMAC-SHA256, 600,000 iterations,
AES-256-GCM) and then wrapped with Windows DPAPI, so a copied `vault.dat` is useless without both your Windows account
and your PIN. The app can't protect you from malware running on your PC, or from someone using it while the app is unlocked.

Read [SECURITY.md](SECURITY.md) for the full threat model and for how to report a vulnerability privately.

## Build from source

You need Windows 10/11 and the [.NET SDK 10](https://dotnet.microsoft.com/download) or newer.

```powershell
git clone https://github.com/lejhak44/ClipboardManagerApp.git
cd ClipboardManagerApp
dotnet build
dotnet test
$env:CLIPBOARDMANAGER_DATA_DIR = "$env:TEMP\ClipboardManager-dev"   # keep your real vault out of the way
dotnet run --project src/ClipboardManager
```

To build the same single-file `.exe` as a release: `dotnet publish src/ClipboardManager -p:PublishProfile=win-x64`.
[CONTRIBUTING.md](CONTRIBUTING.md) has the details.

## Under the hood

Notes for developers and reviewers:

- **WPF on .NET 10**, plain code-behind with small view models, and a single third-party runtime dependency (Markdig).
- **Layered encryption:** PBKDF2 key derivation, AES-GCM authenticated encryption with a fresh nonce on every save,
  and a DPAPI wrapper. Saves are crash-safe (write to a temp file, then swap), and the key is wiped from memory on exit.
- **Clipboard privacy:** secret copies carry the `ExcludeClipboardContentFromMonitorProcessing`,
  `CanIncludeInClipboardHistory` and `CanUploadToCloudClipboard` formats. Busy-clipboard errors are retried.
- **Live language switching:** every text is a `DynamicResource` key in a per-language `ResourceDictionary`, layered over
  English so a missing translation falls back instead of going blank. Tests check that all languages have the same keys
  and placeholders, and that no window has hard-coded text.
- **One guide, two places:** the user guide is Markdown in `docs/user-guide/`, embedded in the `.exe` and rendered to a
  themed WPF `FlowDocument` (parsed with [Markdig](https://github.com/xoofx/markdig)). GitHub shows the same files.
  Tests check that every language has the same topics and documents every keyboard shortcut the app handles.
- **Live theming:** every color is a `DynamicResource`. Switching themes swaps one merged dictionary, follows the
  Windows setting in *Auto* mode, and darkens the title bar through DWM.
- **Display scaling:** one shared `ScaleTransform` is used as every window's `LayoutTransform`, so the whole UI zooms together.
- **Single instance:** a named mutex, plus an event that tells the running copy to show itself.
- **Quality gates:** xUnit v3 tests (real crypto, isolated temp folders), GitHub Actions CI with warnings as errors,
  and releases built from version tags with a SHA-256 checksum.
- **Spec-driven development** with [OpenSpec](https://github.com/Fission-AI/OpenSpec) (see below).

### Project structure

```text
src/ClipboardManager/          the app: Views, ViewModels, Services, Models, Themes
tests/ClipboardManager.Tests/  xUnit tests
openspec/specs/                how the app behaves today, one spec per capability
openspec/changes/              planned changes: proposal, delta specs, design, tasks
docs/user-guide/               the user guide (en.md, fil.md), also shown in the app's Help window
docs/images/                   screenshots for this README
.github/workflows/             CI and release pipelines
```

## How this project is planned

Behavior is written down before it is built. [`openspec/specs/`](openspec/specs) holds the current requirements
(for example [vault security](openspec/specs/vault-security/spec.md) and [clipboard copy](openspec/specs/clipboard-copy/spec.md)),
each with testable scenarios. A new feature starts as a change proposal in [`openspec/changes/`](openspec/changes), with
the reason, the requirement changes, a design and a task list. It is implemented and reviewed against that list, then
archived, which merges its requirements into the specs. Finished changes are kept in `openspec/changes/archive/`, so the
history of every decision stays in the repository.

## Roadmap

Ideas being considered (not promises):

- Auto-lock after a period of inactivity
- Clear secret values from the clipboard after a short time
- Encrypted export and import, for backups and moving to a new PC
- Code-signed releases and a winget package

Suggestions are welcome. Please open an issue.

## Contributing

Bug reports, ideas and pull requests are welcome. Start with [CONTRIBUTING.md](CONTRIBUTING.md), and please follow the
[Code of Conduct](CODE_OF_CONDUCT.md). Changes are listed in the [CHANGELOG](CHANGELOG.md).

## License

[MIT](LICENSE). You can use, change and share it freely. Keep the copyright notice.
