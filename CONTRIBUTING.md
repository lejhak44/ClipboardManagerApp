# Contributing to Clipboard Manager

Thanks for your interest! Bug reports, ideas, translations and pull requests are all welcome.
This guide explains how to build the app, how the code is organized, and how changes are planned and reviewed.

By taking part you agree to the [Code of Conduct](CODE_OF_CONDUCT.md).
Please report security problems privately, as described in [SECURITY.md](SECURITY.md).

## Prerequisites

- **Windows 10 or 11.** The app uses WPF and Windows DPAPI, so it only builds and runs on Windows.
- **[.NET SDK 10](https://dotnet.microsoft.com/download) or newer.** `global.json` asks for at least 10.0.100.
- **An editor**, for example Visual Studio 2026, JetBrains Rider, or VS Code with the C# Dev Kit.
- **Optional: [Node.js](https://nodejs.org) 20 or newer**, to run the OpenSpec CLI (see [Planning changes with OpenSpec](#planning-changes-with-openspec)).

## Build and run

```powershell
git clone https://github.com/lejhak44/ClipboardManagerApp.git
cd ClipboardManagerApp
dotnet build
```

### Always use a separate data folder while developing

By default the app reads and writes your **real** vault in `%APPDATA%\ClipboardManager`.
While developing, point it to a throwaway folder with the `CLIPBOARDMANAGER_DATA_DIR` environment variable:

```powershell
$env:CLIPBOARDMANAGER_DATA_DIR = "$env:TEMP\ClipboardManager-dev"
dotnet run --project src/ClipboardManager
```

The variable lasts only for that terminal window. In Visual Studio or Rider, add it to the run configuration's environment variables instead.
To start over with a fresh vault, delete that folder.

Things that surprise people the first time:

- **Only one copy runs at a time.** If the app is already running (look for its tray icon), `dotnet run` just brings
  that copy to the front and exits. Exit the running copy first from its tray menu.
- **Creating a vault turns on "Start with Windows"** for the `.exe` that created it, including a development build.
  Turn it off in Settings (or the tray menu) when you're done testing.
- **Closing the window doesn't quit.** It hides to the tray. Use the tray menu's exit item to quit.

## Running tests

The tests live in `tests/ClipboardManager.Tests` (xUnit v3 on Microsoft.Testing.Platform, which `global.json` turns on).
From the repository root:

```powershell
dotnet test
```

CI runs the same tests in Release mode after a build that treats warnings as errors. To run exactly what CI runs:

```powershell
dotnet build -c Release -warnaserror
dotnet test -c Release --no-build
```

Good to know:

- Tests never touch your real data. Each test works in its own temporary folder.
- Vault tests use the real key derivation (600,000 PBKDF2 iterations), so they take a few seconds in total.
- Vault tests use Windows DPAPI, so the tests only run on Windows.

## Project layout

```text
ClipboardManagerApp.slnx          solution
Directory.Build.props             version, author and repository URL, shared by all projects
src/ClipboardManager/
  App.xaml(.cs)                   startup, single instance, tray icon, app-wide settings
  Models/                         Preset, CredentialField, VaultData, AppSettings
  Services/                       vault encryption, clipboard, settings, theme, display size, startup
  ViewModels/                     view models for the main window and the preset editor
  Views/                          windows: PIN screen, main, preset editor, settings, change PIN
  Themes/                         Light and Dark color palettes, shared styles
  Localization/                   one text dictionary per language: en.xaml (the fallback), fil.xaml
  Converters/                     XAML value converters
  Assets/                         app icon and logo
tests/ClipboardManager.Tests/     xUnit tests
docs/user-guide/                  the user guide, one Markdown file per language (also shown in the app)
docs/images/                      screenshots used by README.md
THIRD-PARTY-NOTICES.md            licenses of the components the app ships with (shown under Help → About)
openspec/                         specifications and change proposals
.github/                          CI and release workflows, issue and PR templates
```

## Code style

`.editorconfig` records the style the code already uses, and most editors apply it automatically. In short:

- 4 spaces, file-scoped namespaces, `var` where the type is obvious.
- Private fields are `_camelCase`. Mutable private static fields are `s_camelCase`. Constants and `static readonly` fields are `PascalCase`.
- Braces may be left out for one-line guard clauses.
- Comments explain *why*, not *what*.

A few app-specific rules:

- **Colors:** use the brush keys from `Themes/Light.xaml` / `Themes/Dark.xaml` with `{DynamicResource ...}`, never
  hard-coded colors, so switching themes updates every window.
- **New windows** call `UiScaleService.Attach(this)` in their constructor, so the display size setting applies to them.
- **Text:** never hard-code user-facing text. Add a key to every file in `Localization/` and use
  `{DynamicResource Key}` in XAML, or `Loc.T("Key")` / `Loc.F("Key", args)` in code. See [Translating](#translating).
- **Secrets:** never log, write to disk unencrypted, or show field values that are marked secret.
- **Dependencies:** please open an issue before adding a NuGet package to the app. Pin its exact version and add it,
  with its license text, to `THIRD-PARTY-NOTICES.md` (a test checks that every package is listed).

## Translating

Every text the app shows lives in `src/ClipboardManager/Localization/`, one WPF `ResourceDictionary` per language:
`en.xaml` (English) and `fil.xaml` (Filipino). English is always loaded underneath the active language, so a key that
a translation lacks falls back to English instead of showing nothing.

### Adding or changing a text

1. Add the key to `en.xaml` and to every other language file. Keys are grouped by window, for example `Main.Copy`
   or `Editor.Error.NoName`.
2. Use it with `{DynamicResource Main.Copy}` in XAML, or `Loc.T("Main.Copy")` in code. For text with values,
   write `{0}`, `{1}` placeholders and use `Loc.F("Toast.Copied", label, preset)`.
3. Text built in code doesn't update by itself when the language changes. Refresh it in a
   `LocalizationService.LanguageChanged` handler, and unsubscribe when the window closes.

### Adding a language

For example, Spanish (`es`):

1. Copy `en.xaml` to `es.xaml` in the same folder and translate every value. Keep the keys and every `{0}` placeholder
   exactly as they are. Set `Language.NativeName` to the language's own name, `Español`.
2. Add one line to `LocalizationService.Languages` in `Services/LocalizationService.cs`:

   ```csharp
   ("es", "Español"),
   ```

   The language now appears in Settings and in the tray menu. *Automatic* picks it for anyone whose Windows display
   language is Spanish.
3. Copy `docs/user-guide/en.md` to `docs/user-guide/es.md` and translate it (see [Editing the user guide](#editing-the-user-guide)).
   Until it exists, Help shows the English guide.
4. Run `dotnet test`. The tests fail if a key, a placeholder, the native name or a guide topic doesn't match.
5. Start the app with a separate data folder (see [Build and run](#build-and-run)), pick the language, and look at every
   window, the tray menu, Help and a few error messages. Some languages need more room, so check that nothing is cut off.

## Editing the user guide

The guide lives in `docs/user-guide/<language>.md`. The same files are shown on GitHub and, embedded in the `.exe`,
in the app's Help window. Change every language in the same pull request.

- **Topics.** Each `##` section starts with a comment such as `<!-- topic: security -->`. GitHub hides it; the app uses it
  for the table of contents and for **F1**, which opens the topic that fits the current window (`HelpTopic` in
  `Services/HelpService.cs`, chosen by each window's `IHelpContext`). Every language must have the same topics in the
  same order, and the ids are never translated.
- **Supported Markdown.** Headings `#` to `###`, paragraphs, bullet and numbered lists, `**bold**`, `*italic*`,
  `inline code`, `[links](https://...)`, `> quotes`, pipe tables and `---`. No images (the README has the screenshots),
  no raw HTML apart from the topic comments, and only `http`/`https` links.
- **Shortcuts.** Write keys as inline code, for example `` `Ctrl+F` ``, which the app shows as a key cap, and use the
  same key names in every language. When you add a shortcut to `MainWindow`, document it in every guide.
- **Facts.** Security statements must match `SECURITY.md` and the specs in `openspec/specs/`.

`dotnet test` checks the topics, the Markdown subset, the shortcuts, and that the app shows exactly the files in
`docs/user-guide/`.

## Updating screenshots

The README's screenshots live in `docs/images/`. Retake them when the UI changes visibly:

1. Point the app at an empty folder (`$env:CLIPBOARDMANAGER_DATA_DIR = Join-Path $env:TEMP cm-screenshots`), start it, and create
   a vault. **Never use your real data.**
2. Add a few presets with made-up values only, for example `alex.rivera@example.com`. Use English, the default
   window size and 100% display size.
3. Capture just the window (`Win+Shift+S`, window mode), without the mouse pointer over a button.
4. Save as PNG over the existing files: `pin-screen.png`, `main-light.png`, `main-dark.png`, `preset-editor.png`, `help.png`.
   Keep each under about 150 KB, and update the alt text in `README.md` if the picture changed.
5. Turn off *Start with Windows* in that test vault's Settings, exit the app, and delete the temporary folder.

## Branches and pull requests

The project uses [GitHub flow](https://docs.github.com/en/get-started/using-github/github-flow):

1. Fork the repository (or, for maintainers, branch from `main`).
2. Name your branch `feature/<short-kebab-title>` for new features or `bugfix/<short-kebab-title>` for fixes,
   for example `feature/auto-lock` or `bugfix/tray-icon-blurry`.
3. Keep each pull request to one feature or fix.
4. Open the pull request against `main` and fill in the template. CI must pass before it is merged.

Before you open the pull request, check that:

- `dotnet build -c Release -warnaserror` succeeds (CI treats warnings as errors),
- `dotnet test` passes,
- `openspec validate --all --strict` passes, if you changed anything under `openspec/`,
- you tried the change by hand with `CLIPBOARDMANAGER_DATA_DIR` set,
- `README.md`, the user guide and `CHANGELOG.md` are updated if users will notice the change.

## Planning changes with OpenSpec

This project uses [OpenSpec](https://github.com/Fission-AI/OpenSpec) for spec-driven development:
behavior is written down before it is coded.

- `openspec/specs/` describes how the app behaves **today**, one folder per capability
  (for example `vault-security`, `clipboard-copy`).
- `openspec/changes/` holds **proposed** changes that are not finished yet. Each change has a `proposal.md` (why),
  delta specs (what behavior is added, modified or removed), a `design.md` (how) and a `tasks.md` (checklist).

Install the CLI once (or prefix the commands below with `npx @fission-ai/openspec@2` instead of `openspec`):

```powershell
npm install -g @fission-ai/openspec@2
```

The loop for a change that affects behavior:

1. **Propose.** `openspec new change <kebab-name>` creates the folder. Write the proposal, delta specs, design and tasks.
   Start the name with the local date and time, for example `2026-12-08-1430-add-preset-groups`; archiving keeps that name.
2. **Validate.** `openspec validate <kebab-name> --strict` checks the format.
3. **Review.** Open a pull request with just the proposal if you want feedback before coding.
4. **Apply.** Implement `tasks.md` in order and tick each box as you finish it.
5. **Archive.** After the pull request is merged, `openspec archive <kebab-name>` moves the change into
   `openspec/changes/archive/` and merges its delta specs into `openspec/specs/`.

Typo fixes, refactors and bug fixes that make the app match an existing spec don't need a change proposal.

If you use an AI coding assistant, the OpenSpec skills in `.claude/skills/` and `.agents/skills/` teach it the same workflow.

## Releasing

*For maintainers.* Releases are built by GitHub Actions ([`.github/workflows/release.yml`](.github/workflows/release.yml))
from a version tag. Nobody builds release files by hand.

1. Set the new version in [`Directory.Build.props`](Directory.Build.props), for example `<Version>1.2.0</Version>`.
   Use [semantic versioning](https://semver.org): bug fixes bump the patch number, new features the minor number.
2. In [`CHANGELOG.md`](CHANGELOG.md), move the items under `[Unreleased]` to a new `[1.2.0] - YYYY-MM-DD` section.
3. Commit both through a pull request, as usual, and merge it into `main`.
4. Check that the release will pass, then tag `main` and push the tag:

   ```powershell
   git switch main
   git pull
   ./.github/scripts/check-release.ps1 -Tag v1.2.0
   git tag v1.2.0
   git push origin v1.2.0
   ```

The workflow then:

- stops if the tag isn't exactly `v` + `<Version>`, or if any `YOUR-…` placeholder is left in the repository
  (the same checks as `check-release.ps1`),
- runs the tests and publishes the self-contained `.exe` with the `win-x64` publish profile,
- checks that the `.exe` carries the same version,
- creates the GitHub release with `ClipboardManager-<version>-win-x64.exe`, its `.sha256` checksum file, and notes generated from the merged pull requests.

To try the release build locally, without creating a release:

```powershell
dotnet publish src/ClipboardManager -p:PublishProfile=win-x64
```

The `.exe` is written to `publish\ClipboardManager.exe`.
