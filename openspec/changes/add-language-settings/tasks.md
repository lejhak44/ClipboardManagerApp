# Tasks

## 1. Localization infrastructure

- [x] 1.1 Create `Localization/en.xaml` and `Localization/fil.xaml` (with `Language.NativeName` and `App.Name`) and merge `en.xaml` in `App.xaml` after the styles; verify the app builds and starts unchanged
- [x] 1.2 Add `Services/LocalizationService.cs` (`Languages`, `Resolve`, `Apply` with the overlay dictionary, `Current`, `LanguageChanged`) and the `Loc.T`/`Loc.F` helpers; verify unit tests for `Resolve` (Automatic with fil-PH, tl-PH, en-US and ja-JP; explicit en and fil; unsupported code) pass
- [x] 1.3 Add `AppSettings.Language` and apply the resolved language in `App.OnStartup` before the first window; verify a settings test loads an older `settings.json` without `Language` as Automatic and round-trips `"fil"`
- [x] 1.4 Add the key-parity and placeholder-parity guard tests; verify they pass on the two starter files

## 2. XAML text to resources

- [x] 2.1 Move all text in `UnlockWindow.xaml` and `ChangePinWindow.xaml` to resources (English and Filipino); verify both windows look the same as before in Filipino
- [x] 2.2 Move all text in `MainWindow.xaml` (top bar, search placeholder, empty states, tip, buttons, tooltips) to resources; verify by launching with a temp data folder in both languages
- [x] 2.3 Move all text in `PresetEditorWindow.xaml` and `SettingsWindow.xaml` to resources; verify both windows in both languages
- [x] 2.4 Add the "no hard-coded XAML text" and "used keys exist" guard tests; verify they pass, and fail when a literal `Text="Hello"` is added temporarily

## 3. Code-behind text to resources

- [x] 3.1 Localize `App.xaml.cs`: tray menu items, tray tooltip, first-hide notification, startup-setting error; verify the tray menu in both languages
- [x] 3.2 Localize `UnlockWindow.xaml.cs` (mode titles and subtitles via `SetResourceReference`, all errors, the busy label, the reset dialog, `VaultError` messages) and `ChangePinWindow.xaml.cs`; verify every error path in both languages (short PIN, mismatch, wrong PIN, lockout, foreign vault)
- [x] 3.3 Localize `MainWindow.xaml.cs` (toasts, delete dialog, save error, theme-toggle tooltip, size toast), `PresetEditorWindow.xaml.cs` (titles, header, validation errors, "New field" label) and `SettingsWindow.xaml.cs` (size names); verify each message in both languages
- [x] 3.4 Replace `Preset.FieldSummary` with `FieldSummaryConverter`, use `Loc` in `FieldViewModel.DisplayValue`, switch `UiScaleService.Levels` to resource keys, and make `VaultData.CreateDefault(workName, personalName)` take localized names from `UnlockWindow`; verify the sample-preset test is updated and the guard tests cover the new `Loc` keys

## 4. Picking and live switching

- [x] 4.1 Add the language picker (Automatic / English / Filipino pills) to `SettingsWindow` and a Language submenu with check marks to the tray menu, both saving immediately through `App.SetLanguage`; verify the choice persists across restarts
- [x] 4.2 Add `LanguageChanged` handlers: tray texts, theme-toggle tooltip, size name, editor header, main list and detail refresh, Unlock mode texts. Unsubscribe on close. Verify by switching from the tray with each window open in turn (PIN screen, main, editor, settings, change PIN) that every visible text changes and typed input is kept

## 5. Translations

- [ ] 5.1 Complete `en.xaml` with natural English for every key and `fil.xaml` reusing the current Tagalog wherever it still fits; verify the parity tests pass and the author proofreads both files

## 6. Documentation

- [x] 6.1 Add a "Languages" section to `README.md` (supported languages, how Automatic works, the `MessageBox` button note) and a "Translating" section to `CONTRIBUTING.md` (copy `en.xaml`, add one line to `Languages`, run the tests); verify the steps by dry-running them for a dummy language that is not committed
- [x] 6.2 Add the language feature, and the note that non-Filipino Windows users now see English by default, to `CHANGELOG.md`; verify the entry is under the right version

## 7. Integration check

- [x] 7.1 Run `dotnet build -warnaserror`, `dotnet test` and `openspec validate --all --strict`, then walk the main flows (create vault, add, copy, edit, delete preset, change PIN, reset) in English and in Filipino; verify there is no untranslated or blank text

## Workflow follow-up

- Archive this change after it is merged, creating `openspec/specs/localization/spec.md`.
