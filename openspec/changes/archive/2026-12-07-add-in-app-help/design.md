# Design

## Context

- After `add-language-settings`, all UI text comes from `Localization/<code>.xaml` through `DynamicResource`/`Loc`, and `LocalizationService.LanguageChanged` signals live switches.
- After `prepare-open-source-release`, `Directory.Build.props` holds the version and `RepositoryUrl`, and the URL is exposed as `AssemblyMetadata`. The test project exists.
- Brushes are theme resources (`DynamicResource`), and every window calls `UiScaleService.Attach`.
- The app makes no network calls, and Help must keep it that way (spec: works offline).

## Goals / Non-Goals

**Goals:**
- One guide per language, written once, readable on GitHub and inside the app.
- Help that looks native: themed, scaled, keyboard-friendly, with selectable and copyable text.
- Tests that keep the guide and the app in sync: topics, shortcuts, languages.

**Non-Goals:**
- Images inside the in-app guide (the README carries screenshots).
- Search inside Help.
- Online help, update checks, or telemetry.
- A full Markdown/HTML renderer. Only the subset listed below.

## Decisions

### The guide is Markdown in `docs/user-guide/`, embedded at build time
`ClipboardManager.csproj` embeds `..\..\docs\user-guide\*.md` with `LogicalName="UserGuide.%(Filename).md"`, and also embeds `THIRD-PARTY-NOTICES.md`. `HelpService.LoadGuide(code)` reads `UserGuide.<code>.md` and falls back to `UserGuide.en.md`. GitHub renders the same files, which satisfies the spec's "same guide" requirement by construction.
- *Strings in the language dictionaries*: long multi-paragraph text in XAML is painful to write and to translate, and GitHub couldn't show it.
- *A separate copy for the docs*: two copies drift apart.

### Topics are marked with invisible HTML comments
Each `##` topic heading is preceded by `<!-- topic: getting-started -->` (also `presets`, `copying`, `security`, `settings`, `troubleshooting`). GitHub hides HTML comments, and the builder reads them. Topic ids are language-independent, so context-aware F1 (`HelpTopic` enum, mapped to ids) works in every language.
- *Anchoring by heading text*: differs per language.
- *Anchoring by section order*: breaks silently when a translator reorders sections.
- *`{#id}` heading attributes*: GitHub shows them literally.

### Markdig parses, our builder renders to a `FlowDocument`
`Markdig` (BSD-2-Clause, widely used, maintained) parses with the pipe-table extension. `MarkdownFlowDocumentBuilder` walks the syntax tree and supports only:
- headings H1–H3;
- paragraphs, bullet and numbered lists (nested);
- `**bold**`, `*italic*`;
- inline code, styled as a key cap for shortcuts;
- links;
- block quotes, rendered as a callout with an accent left border;
- pipe tables;
- thematic breaks.

Anything else is rendered as plain text, and a test keeps the guide inside the subset. Colors use `SetResourceReference` with the theme brushes, so a theme switch repaints an open Help window. A `FlowDocumentScrollViewer` shows the result, with selectable text and the `UiScaleService` zoom.
- *Hand-written parser*: Markdown has many edge cases (emphasis, nesting), and a robust parser is not this project's focus.
- *Markdig.Wpf*: it is unmaintained, and its styles fight the app's theme system.
- *WebView2 + HTML*: a heavy runtime dependency, a separate process, harder theming, and against the no-network spirit.

### `HelpWindow`: modeless, ownerless, single instance
`App.ShowHelp(HelpTopic? topic)` creates the window once, or reuses it, then shows and activates it and scrolls to the topic. The window has no `Owner`, so it stays open when the main window hides to the tray and can sit beside the main window. It mirrors the main window's "always on top" setting so an always-on-top main window doesn't cover it. Closing Help disposes it. The layout is a table of contents on the left (one entry per topic, plus "About"), the guide on the right, and an About panel at the end of the list.

### F1 through a class handler
In `App.OnStartup`, `EventManager.RegisterClassHandler(typeof(Window), Keyboard.PreviewKeyDownEvent, …)` handles F1 for every window, including ones added later. The topic is picked from the sender: `UnlockWindow` uses its mode, `PresetEditorWindow` → `presets`, `SettingsWindow`/`ChangePinWindow` → `settings`/`security`, and `MainWindow` → `getting-started` when the vault is empty, otherwise `copying`.

### About data
`AppInfo.Version` comes from `AssemblyInformationalVersionAttribute`, cut at `+` to drop the commit hash the SDK appends. `AppInfo.RepositoryUrl` comes from `AssemblyMetadata("RepositoryUrl")`. The website link is hidden while the URL still contains `YOUR-USERNAME`. The data folder comes from `AppPaths.DataDir`. "Open folder" creates the folder if needed, then starts `explorer.exe` with it. "Open-source licenses" shows the embedded `THIRD-PARTY-NOTICES.md` in the same viewer.

### Links
`Hyperlink.RequestNavigate` opens the link only when its scheme is `http` or `https`, through `Process.Start` with `UseShellExecute = true`. Any other link is not navigated. The guide is trusted embedded content, but the rule costs nothing and matches the spec.

### Welcome flag
`AppSettings.WelcomeShown` (bool). `App.OnUnlocked(firstRun: true)` opens Help on `getting-started` when the flag is false, then sets it. The flag lives in preferences, not in the vault, so a vault reset doesn't bring the welcome back.

### Language and theme live updates
`HelpWindow` subscribes to `LocalizationService.LanguageChanged`. It reloads the guide for the new language, rebuilds the table of contents, and re-selects the current topic by id. Theme updates come for free from `SetResourceReference`, and scale from `UiScaleService.Attach`.

### Guide writing rules
The guide states each shortcut in a table, and both languages use the same key names (`Ctrl+1`, `F1`, …). Tests can then check that each guide mentions every shortcut that `MainWindow` handles.

## Risks / Trade-offs

- [Help is already open when a modal dialog (Settings, editor) opens, so WPF disables it until the dialog closes] → Accepted, and noted in the troubleshooting topic. Help opened *during* a dialog, for example with F1, works normally.
- [A translator removes or renames a topic comment, which breaks context-aware F1] → A test requires every language's guide to have exactly the English topic ids, in order.
- [Markdig adds roughly 0.5 MB and one supply-chain dependency] → It is pinned to an exact version, only parses trusted embedded text, and is listed in `THIRD-PARTY-NOTICES.md`.
- [A `FlowDocument` with many blocks is slow to build] → The guide has a few hundred lines. It is built only when Help opens or the language changes.
- [Screenshots go stale after UI changes] → CONTRIBUTING documents how to retake them with a demo vault in a temporary data folder.

## Migration Plan

`settings.json` files without `WelcomeShown` deserialize as `false`. Existing users would get the welcome only if they create a new vault. Opening the vault they already have doesn't trigger it.
