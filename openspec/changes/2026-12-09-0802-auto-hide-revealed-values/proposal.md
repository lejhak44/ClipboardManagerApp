# Proposal

## Why

A secret value revealed with 👁 in the main window stays on screen until the user clicks the button again or switches preset. Users often forget, so a password can sit in plain view for anyone passing by or screen-sharing. Hiding it again by itself after a short time closes that gap. At the same time the Settings window has grown into one long list of options, and adding another one is a good moment to group them so each setting is easy to find.

## What Changes

- A secret value revealed in the main window is masked again automatically after a set time (30 seconds by default). Revealing it again starts a new countdown; hiding it by hand or switching preset cancels it, as today.
- Settings gets a new "Auto-hide revealed values" checkbox (on by default) and a number box for how many seconds a value stays visible (5 to 300). The number box is disabled while auto-hide is off. Both are saved at once, like every other setting.
- The Settings window is reorganized into titled sections: **Appearance** (theme, language, display size), **Window** (always on top, start with Windows) and **Privacy and security** (auto-hide, change master PIN). The window scrolls when it doesn't fit the screen, for example at 150% size on a small display.
- The preset editor keeps its current reveal behavior (no timer), so a value isn't hidden while the user is typing it.
- New text in English and Filipino; the user guides describe the new setting and the auto-hide behavior.

## Capabilities

### New Capabilities

_None._

### Modified Capabilities

- `clipboard-copy`: "Secret values are masked on screen" changes. A revealed value in the main window is masked again after the auto-hide time when auto-hide is on.
- `appearance-settings`: adds the auto-hide preferences (on/off and seconds, with their limits and defaults) and a requirement that the Settings window groups its options into titled sections and stays usable at every display size.

## Impact

- **Code**: `AppSettings` (two new preferences), `FieldViewModel` (reveal countdown), `MainWindow` (passes the auto-hide time on reveal, stops countdowns when the fields are replaced), `SettingsWindow.xaml` / `.xaml.cs` (sections, scrolling, new controls), `App` (setter that saves the new preferences).
- **Localization**: new keys in `en.xaml` and `fil.xaml`; the `Main.Settings.ToolTip` text may mention privacy.
- **Docs**: Settings and Copying sections of `docs/user-guide/en.md` and `fil.md`; `CHANGELOG.md`.
- **Tests**: settings defaults, save/load and limits for the new values; the reveal countdown.
- **Compatibility**: an existing `settings.json` without the new values loads with auto-hide on at 30 seconds. No new dependencies.
