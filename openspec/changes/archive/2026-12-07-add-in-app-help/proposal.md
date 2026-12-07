# Proposal

## Why

New users get no guidance inside the app. They have to discover what a preset is, that secret fields stay out of Win+V history, which keyboard shortcuts exist, and that a forgotten PIN means losing the vault. The only hints are a few tooltips and one tip line. People who download the app from GitHub need a guide in the app itself, in their language. The guide must also stay in sync with the documentation in the repository.

## What Changes

- **User guide as Markdown**, one file per language: `docs/user-guide/en.md` and `docs/user-guide/fil.md`. It covers getting started, managing presets, copying and shortcuts, security and privacy, settings, and troubleshooting. The same files are readable on GitHub and built into the app, so there is one source of truth.
- **Help window**: a table of contents plus the guide, in the active language, following the theme and display size, and updating live when the language changes.
- **Open Help from anywhere**: a Help button in the main window, **F1** in every app window (context-aware: it opens the topic that fits the current window), a "How does this work?" link on the PIN screen, and a Help item in the tray menu. Help never requires the PIN.
- **Welcome**: the first time a vault is created, Help opens once on "Getting started".
- **About**: version, license, the project's website link, the data folder location with an "Open folder" button, and the open-source licenses of bundled components.
- **Screenshots** of the final UI added to the README. They were deferred from `prepare-open-source-release`.
- New dependency **Markdig** (BSD-2-Clause) to parse the guide. `THIRD-PARTY-NOTICES.md` lists it.

## Capabilities

### New Capabilities
- `in-app-help`: the built-in user guide, where it can be opened, how it is navigated, and the About information.

### Modified Capabilities
- (none) Opening Help adds entry points but changes no existing requirement. The tray menu requirement already says "at least".

## Impact

- **Code:** new `Views/HelpWindow.xaml(.cs)`, `Services/HelpService.cs` (guide loading, topics, Markdown-to-`FlowDocument` builder), `Services/AppInfo.cs` (version, repository URL). Changes to `App.xaml.cs` (F1 class handler, tray item, single Help window, welcome), `MainWindow.xaml` (Help button), `UnlockWindow.xaml` (help link), `AppSettings` (`WelcomeShown`), and the language files (new keys).
- **Build:** the csproj embeds `docs/user-guide/*.md` and `THIRD-PARTY-NOTICES.md`, and adds the `Markdig` package.
- **Docs:** new `docs/user-guide/en.md`, `docs/user-guide/fil.md`, `docs/images/*.png`, `THIRD-PARTY-NOTICES.md`. README, CONTRIBUTING and CHANGELOG are updated.
- **Depends on:** `prepare-open-source-release` (tests, `AppInfo` metadata) and `add-language-settings` (`LocalizationService`, language files).
