# Tasks

## 1. The user guide

- [x] 1.1 Write `docs/user-guide/en.md` with topic comments (`getting-started`, `presets`, `copying`, `security`, `settings`, `troubleshooting`), a shortcut table, and the security facts checked against the `vault-security` and `clipboard-copy` specs; verify it renders correctly in a Markdown preview
- [x] 1.2 Write `docs/user-guide/fil.md` with the same topics, in the same order; verify by reading it side by side with `en.md`
- [x] 1.3 Add guide tests: a guide exists for every language in `LocalizationService.Languages`; topic ids match English in order; only the supported Markdown subset is used (no images or raw HTML besides topic comments; links are http/https); every shortcut handled in `MainWindow` and F1 appear in each guide. Verify `dotnet test` passes

## 2. Rendering the guide

- [x] 2.1 Add the pinned `Markdig` package, embed `docs/user-guide/*.md` and `THIRD-PARTY-NOTICES.md` in the csproj, and add `HelpService.LoadGuide` with the English fallback; verify a test loads each embedded guide and the fallback for an unknown code
- [x] 2.2 Implement `MarkdownFlowDocumentBuilder` (headings, paragraphs, nested lists, emphasis, inline code as key caps, links, quotes, pipe tables, rules, topic markers) using theme brushes through `SetResourceReference`; verify STA unit tests check the produced block structure, link targets and topic lookup on a sample document
- [x] 2.3 Add `THIRD-PARTY-NOTICES.md` with Markdig's license text, copied from the package; verify it matches the license file inside the restored package

## 3. Help window and About

- [x] 3.1 Add `Services/AppInfo.cs` (version without the `+hash`, repository URL, placeholder detection); verify a test asserts the version equals `<Version>` in `Directory.Build.props`
- [x] 3.2 Create `HelpWindow` (table of contents + `FlowDocumentScrollViewer` + About panel with version, license, website link, data folder with Open button, open-source licenses), using localized resource keys in English and Filipino; verify it opens and navigates by topic in both themes and at 150% size
- [x] 3.3 Implement safe link handling (http/https only, shell-execute) and "Open folder"; verify clicking a guide link opens the browser and "Open folder" opens `CLIPBOARDMANAGER_DATA_DIR`
- [x] 3.4 Reload on `LanguageChanged` while keeping the selected topic; verify by switching languages from the tray with Help open on the settings topic

## 4. Entry points

- [x] 4.1 Add `App.ShowHelp(topic)` (single instance, mirrors always-on-top), the Help tray item, the Help button in `MainWindow`, and the "How does this work?" link on `UnlockWindow`; verify each opens the same single window
- [x] 4.2 Register the F1 class handler with context topics (PIN screen in create and unlock mode, main, editor, settings, change PIN); verify F1 in each window opens the expected topic
- [x] 4.3 Add `AppSettings.WelcomeShown` and open Help on "Getting started" after the first vault creation only; verify with a fresh temp data folder that it opens once and not again after a reset

## 5. Documentation and screenshots

- [x] 5.1 Capture screenshots (PIN screen, main window light and dark, preset editor, Help window) using a demo vault in a temporary data folder, save them in `docs/images/`, and add them to `README.md` with alt text; verify every image link resolves
- [x] 5.2 Link the user guide (English and Filipino) from `README.md`, and add "Editing the user guide" (topic comments, supported Markdown, keeping languages in sync) and "Updating screenshots" sections to `CONTRIBUTING.md`; extend "Translating" to include the guide file. Verify the links resolve
- [x] 5.3 Add the Help feature to `CHANGELOG.md`; verify the entry sits under the 1.0.0 version

## 6. Integration check

- [x] 6.1 Run `dotnet build -warnaserror`, `dotnet test`, `dotnet publish -p:PublishProfile=win-x64` and `openspec validate --all --strict`; open Help in the published `.exe` with no network, in both languages and themes. Verify everything passes and works offline

## Workflow follow-up

- Archive this change after it is merged, creating `openspec/specs/in-app-help/spec.md`.
