# Design

## Context

- User-facing text lives in three places: XAML attributes (`Text`, `Content`, `ToolTip`, `Title`, hyperlink text), C# code-behind (toasts, errors, `MessageBox`, unlock-screen modes, tray menu built with WinForms), and a few non-UI spots: `Preset.FieldSummary`, `FieldViewModel.DisplayValue`, `UiScaleService.Levels` names, `VaultData.CreateDefault()` sample names, and `VaultException` (added by `prepare-open-source-release`).
- `ThemeService` already swaps a merged `ResourceDictionary` at runtime, and every brush is used through `DynamicResource`. Open windows repaint instantly. This change uses the same mechanism for text.
- The tray menu is WinForms (`NotifyIcon`/`ContextMenuStrip`). It can't use WPF resources, so its text has to be set in code.

## Goals / Non-Goals

**Goals:**
- Live switching with no restart, consistent with how the theme already works.
- Adding a language means copying one file and adding one line of code.
- Tests catch missing keys, mismatched placeholders and new hard-coded text, so translations can't rot silently.

**Non-Goals:**
- Right-to-left languages.
- Plural rules beyond what the current messages need (none of them depend on plurals).
- Translating the Yes/No buttons of `MessageBox`: Windows draws them in the Windows display language.
- Formatting numbers by the chosen language. Percentages keep the Windows regional format.
- The in-app user guide, which belongs to `add-in-app-help`.

## Decisions

### One XAML `ResourceDictionary` per language, swapped at runtime
`Localization/en.xaml` and `Localization/fil.xaml` hold `sys:String` entries keyed like `Unlock.Create.Title`. `App.xaml` merges `en.xaml` permanently, after the palette and styles. `LocalizationService.Apply(code)` adds, replaces or removes a second, *overlay* dictionary for the active language at the end of `MergedDictionaries`. WPF searches merged dictionaries last-first, so overlay keys win and any key missing from the overlay falls through to English. That is the fallback requirement, for free. `ThemeService` keeps using index 0, and the service tracks its overlay by reference, not by index.
- *`.resx` + `x:Static`*: standard, but values are read once and need a restart to switch. Strongly typed accessors also depend on Visual Studio regenerating `Designer.cs`, which `dotnet build` doesn't do.
- *`.resx` + a custom binding markup extension*: live switching works, but it adds infrastructure that `DynamicResource` already provides.
- *Third-party (e.g. WPFLocalizeExtension)*: a dependency for something the framework can do in about 80 lines.

### How text is referenced
- **XAML:** `{DynamicResource Key}` on `Text`, `Content`, `ToolTip` and `Title`. Hyperlink text uses `<Run Text="{DynamicResource Key}"/>`.
- **Fixed text set from code** (e.g. a mode-dependent title): `element.SetResourceReference(property, key)`, which keeps updating on its own.
- **Formatted or one-off text** (toasts, errors, dialogs): `Loc.T(key)` and `Loc.F(key, args)`. They read `Application.Current.TryFindResource`, use `{0}`-style placeholders, and return the key when there is no `Application`, as in unit tests.
- **Text built in code that must stay live** (tray menu, size name, theme-toggle tooltip, preset-editor header, the main window's preset list and detail): refreshed by a `LocalizationService.LanguageChanged` handler. Each handler is removed when its window closes.

### The language preference
`AppSettings.Language` is a `string?`: `null` means Automatic, otherwise a code such as `"en"` or `"fil"`. A pure function `LocalizationService.Resolve(string? preference, CultureInfo uiCulture)` returns the effective code:
- a supported preference wins;
- otherwise the offered language whose code matches the UI culture or one of its parents (the legacy Tagalog code `tl` counts as `fil`), so with today's two languages Filipino Windows gets `fil`;
- otherwise `en`.

The match is generic on purpose: a contributor who adds a language file and its line in `Languages` gets Automatic support without touching `Resolve`.

An unsupported saved code resolves as Automatic, and Settings shows Automatic. `App.OnStartup` applies the language before the first window is created, next to the theme.

### The language list is code, the names are fixed
`LocalizationService.Languages` is a list of `(Code, NativeName)`: `("en", "English")` and `("fil", "Filipino")`. Native names are deliberately not translated. Users find their language by its own name. The Settings picker reuses the existing `PillRadio` style (Automatic, English, Filipino) to match the theme picker. The tray gets a `Language` submenu with check marks, like the Theme submenu.

### Non-UI text leaves the models
- `Preset.FieldSummary` (which returns "Walang field") is replaced by a `FieldSummaryConverter`.
- `FieldViewModel.DisplayValue` calls `Loc.T` when evaluated. The main window rebuilds its field view models on `LanguageChanged`.
- `UiScaleService.Levels` carries resource keys instead of names.
- `VaultData.CreateDefault(workName, personalName)` takes the sample names as parameters, so `Models` stays free of UI dependencies. `UnlockWindow` passes the localized names.
- `VaultError` values map to the keys `Error.Vault.WrongAccount` and `Error.Vault.Damaged`.

### Key naming
`<Area>.<Element>[.<Variant>]` in PascalCase, e.g. `Main.Search.Placeholder`, `Toast.Copied`, `Tray.Exit`. Only string keys contain a dot. Brush and style keys don't, and the guard tests rely on that. Emoji that belong to a label (e.g. `⚙ Settings`) stay inside the string, so translators see the whole label.

### Guard tests (they read the source tree)
The tests find the repository root by walking up to `ClipboardManagerApp.slnx`, then:
1. **Key parity:** every language file has exactly the keys of `en.xaml`, and no value is empty.
2. **Placeholder parity:** each translated value has the same `{n}` set as its English value.
3. **Used keys exist:** every key used through `DynamicResource` (except `*Brush` keys), `SetResourceReference`, `Loc.T` or `Loc.F` in `src/` exists in `en.xaml`.
4. **No hard-coded XAML text:** under `Views/`, any `Text`, `Content`, `ToolTip` or `Title` attribute value (and inline hyperlink text) that contains a letter must be a markup extension. Emoji-only values pass.
5. **`Resolve` rules:** tested with several cultures and saved values.

## Risks / Trade-offs

- [A `DynamicResource` with a misspelled key shows nothing at runtime, with no error] → Guard test 3 fails the build first.
- [A translator breaks the XML of a language file] → The XAML is compiled, so the build fails with a line number. The guard tests also parse the files.
- [Code-built text is forgotten in a `LanguageChanged` handler and stays in the old language until the window reopens] → Handlers are listed per window in tasks.md and checked manually by switching languages with each window open.
- [`MessageBox` buttons stay in the Windows language] → Accepted, and documented in the README's language section.
- [Filipino wording drifts from what users are used to] → The current Tagalog text is reused as the Filipino translation wherever it still fits.

## Migration Plan

`settings.json` files without `Language` deserialize as `null` (Automatic), so no migration step is needed. Users whose Windows display language isn't Filipino will see English after upgrading. They can switch back in Settings or the tray. The CHANGELOG calls this out.
