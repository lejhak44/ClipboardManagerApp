# Design

## Context

- The main window builds one `FieldViewModel` per field each time a preset is shown (`MainWindow.ShowPreset`). `IsRevealed` is a plain bool toggled by `Reveal_Click`. Switching preset masks everything because the view models are replaced.
- The preset editor has its own `EditableField.IsRevealed`, which this change leaves alone (see specs: "Preset editor is not timed").
- Preferences live in `AppSettings` and are saved as JSON by `SettingsService`. A missing property keeps the C# initializer value, and a damaged file falls back to defaults. Each preference has a setter on `App` (`SetTheme`, `SetAlwaysOnTop`, ...) that stores and saves it.
- `SettingsWindow` is a fixed-width, `SizeToContent="Height"` dialog with one `StackPanel`. `UiScaleService.Attach` puts a `LayoutTransform` on the window's root element, so at 150% the dialog grows taller than many laptop screens.
- WPF has no built-in numeric up/down control, and the project avoids third-party UI packages.

## Goals / Non-Goals

**Goals:**
- A countdown per revealed field that is easy to test without real 30-second waits.
- No timers left running after the fields they belong to are gone.
- A Settings layout that has room for more options later.

**Non-Goals:**
- Showing the remaining seconds on screen.
- Auto-hide in the preset editor.
- Auto-locking the vault or masking values when the window hides to the tray. The countdown keeps running while the window is hidden, so a value revealed before hiding is masked on time anyway.
- Up/down arrow buttons or mouse-wheel stepping on the seconds box.

## Decisions

### 1. The countdown lives in `FieldViewModel` and uses a `DispatcherTimer`
`FieldViewModel` gets `Reveal(TimeSpan? autoHideAfter)` and `StopAutoHide()`. `Reveal` sets `IsRevealed = true` and, when a time is given, (re)starts a one-shot `DispatcherTimer` that sets `IsRevealed = false`. Setting `IsRevealed = false` in any way stops the timer. `MainWindow.Reveal_Click` calls `Reveal(...)` with the time from settings, or `null` when auto-hide is off, and the hide click sets `IsRevealed = false` as today.

- Why a `DispatcherTimer`: its tick runs on the UI thread, so the property change reaches the binding with no extra dispatching.
- Why per field: the spec says each field counts down on its own. One window-level timer would need a list of deadlines and would do the same job with more code.
- Alternative considered: `TimeProvider` with `FakeTimeProvider` in tests. Rejected because the fake lives in an extra NuGet package and `TimeProvider` timers fire on thread-pool threads, which would need marshalling back to the UI thread.
- Testability: `Reveal` takes a `TimeSpan`, not seconds from settings, so tests can use about 50 ms on an STA thread (the existing `Sta` helper) and run a `DispatcherFrame` until the tick or a time limit.

### 2. Old view models are told to stop before they are replaced
`ShowPreset` calls `StopAutoHide()` on every current `FieldViewModel` before it builds new ones, also when it shows no preset. Otherwise a pending timer would keep the old view model alive until its tick. This is harmless but untidy, and it would hide a leak if timers were ever made repeating.

### 3. Preferences: a bool and a clamped int on `AppSettings`
```csharp
public const int RevealAutoHideMinSeconds = 5, RevealAutoHideMaxSeconds = 300, RevealAutoHideDefaultSeconds = 30;
public bool RevealAutoHide { get; set; } = true;
public int RevealAutoHideSeconds { get; set => field = Math.Clamp(value, Min, Max); } = RevealAutoHideDefaultSeconds;
```
- Clamping in the setter covers both the Settings box and a hand-edited or damaged file, because System.Text.Json goes through the setter.
- A non-number in the file (for example `"abc"`) makes deserialization fail, and `SettingsService` already falls back to all defaults. That matches the current spec for damaged files, so no special handling is needed.
- `App.SetRevealAutoHide(bool)` and `App.SetRevealAutoHideSeconds(int)` save the values, following the existing setters.
- Range 5 to 300: below 5 seconds a user can barely read the value; above 5 minutes the feature stops protecting anything.

### 4. Seconds box: a filtered `TextBox` that commits on Enter, focus loss and close
- `PreviewTextInput` accepts digits only, and a `DataObject.Pasting` handler rejects pasted text that isn't digits. `MaxLength` is 3.
- The value is committed on `LostKeyboardFocus`, on Enter, and when the window closes. Empty text restores the saved value. A number is clamped and written back to the box, then saved.
- Enter is handled in the box's `PreviewKeyDown`: it commits and marks the event handled, so the dialog's `IsDefault` Close button doesn't close Settings at the same moment. Committing on close also covers Esc and the title-bar close button.
- The box sits beside a "seconds" label and is bound by name, not data binding, like the other controls in this code-behind dialog. `IsEnabled` follows the checkbox.
- Alternative considered: a `Slider`. Rejected because the user asked for a number box, and a slider over 5 to 300 is hard to set to an exact value.

### 5. Settings layout: three titled sections in a scrolling root
- The window's root becomes a `ScrollViewer` (`VerticalScrollBarVisibility="Auto"`) holding the existing card, so `UiScaleService` scales it like before. The window's `MaxHeight` is the screen's work area height, set when the window loads, so `SizeToContent` stops at the screen edge and the content scrolls.
- The Close button stays inside the scrolled content, at the end of the card. Keeping one root avoids a second transform target for `UiScaleService`. At normal sizes nothing scrolls, so nothing changes visually.
- Sections get a new `SectionHeader` text style in `Styles.xaml` (larger, bold, normal case) with a thin divider above every section except the first. The existing uppercase `FieldLabel` labels (Theme, Language, Size) stay as sub-labels inside Appearance.
- Order: Appearance, then Window, then Privacy and security. The most used options come first, and the PIN stays last, where users expect it today.

### 6. Text
New keys (both `en.xaml` and `fil.xaml`): `Settings.Section.Appearance`, `Settings.Section.Window`, `Settings.Section.Privacy`, `Settings.AutoHide`, `Settings.AutoHide.After` (the "Hide after" text before the box, also its accessible name), `Settings.AutoHide.Seconds`, `Settings.AutoHide.Hint`. Section headings replace the current `Settings.Window` and `Settings.Security` labels, so those two keys are removed. `Main.Settings.ToolTip` mentions auto-hide. The localization parity tests enforce that both files match.

## Risks / Trade-offs

- [A user is reading a long value when it hides] → The default of 30 seconds is enough to read any normal password. The time can go up to 5 minutes, and auto-hide can be turned off.
- [Timer tests depend on real time and could be flaky on a slow CI runner] → Use short intervals with a generous upper limit (wait up to a few seconds for a 50 ms timer). Also check that the value is still revealed right after `Reveal`, and avoid exact timing checks.
- [Removing `Settings.Window` and `Settings.Security` breaks a lookup still using them] → `DynamicResource` with a missing key shows nothing instead of crashing. Search for both keys during implementation, and let the localization tests catch leftovers.
- [Settings changed while a value is revealed] → By design, the new value applies from the next reveal (spec). The running countdown is not restarted, which keeps the timer logic simple.

## Migration Plan

No migration step. Older `settings.json` files have neither property and load with auto-hide on at 30 seconds. Downgrading to an older build ignores the unknown properties. Rollback means reverting the commits.
