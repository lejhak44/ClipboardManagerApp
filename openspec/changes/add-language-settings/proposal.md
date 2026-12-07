# Proposal

## Why

Every label, button, message and tray item is hard-coded in Tagalog. Most developers and users who find the project on GitHub can't use it, and reviewers can't evaluate it. At the same time, Filipino-speaking users, the app's original audience, should keep their language. Supporting both is also a chance to show production-grade localization in a WPF app.

## What Changes

- All user-facing text moves out of XAML and C# into one string file per language. The app ships **English** and **Filipino**.
- **Automatic default:** the app uses Filipino when the Windows display language is Filipino, and English otherwise.
- A **language picker** in Settings (Automatic / English / Filipino) and a **Language** submenu in the tray menu. The choice is saved with the other preferences, so the PIN screen already uses it.
- **Live switching:** changing the language updates every open window, the tray menu and later messages at once, with no restart. Anything the user typed stays.
- **Fallback:** if a translation is missing, the English text is shown, never a blank or an internal key.
- Sample presets of a new vault get names in the active language.
- **Guard tests:** every language must define the same texts with the same placeholders, every text the UI uses must exist, and no XAML may contain hard-coded words.
- Docs: a "Languages" section in the README and a "Translating" guide in CONTRIBUTING.

## Capabilities

### New Capabilities
- `localization`: which languages the app offers, how the active language is chosen and changed, and the rule that all app text follows it.

### Modified Capabilities
- (none) Existing requirements keep their behavior. Only the language of their text changes, and the `localization` capability covers that.

## Impact

- **Code:** every file in `Views/`, plus `App.xaml(.cs)`, `ViewModels/ViewModels.cs`, `Models/Models.cs` (`FieldSummary` moves to a converter), `Services/UiScaleService.cs` (level names), `Models/AppSettings.cs` (new `Language` preference).
- **New files:** `Localization/en.xaml`, `Localization/fil.xaml`, `Services/LocalizationService.cs` (with the `Loc` helper), and localization tests.
- **Preferences:** `settings.json` gains an optional `Language` value. Older files without it load as Automatic.
- **Depends on:** `prepare-open-source-release` (test project, README, CONTRIBUTING).
- **Dependencies:** none added.
