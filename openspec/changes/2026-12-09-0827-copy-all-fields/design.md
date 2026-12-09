# Design

## Context

- `MainWindow.CopyField` copies one field through `ClipboardService.SetText(text, isSecret)`, which retries a busy clipboard and marks secret text so clipboard history skips it. Toasts go through `ShowToast(Loc.F(...))`.
- The preset list is a `CollectionView` over `_presets`, sorted by `Preset.Name` ascending and filtered by group (`IsInGroup`) and the search text (`FilterPreset`). `_groupId` is `null` for "All presets".
- The groups side menu has a row with ✏️ (rename) and 🗑 (delete) icon buttons that are disabled for "All presets". The preset detail header has Edit and Delete.
- `Window_PreviewKeyDown` handles only `Ctrl` with no other modifier. `Ctrl+Shift+C` is unused.

## Goals / Non-Goals

**Goals:**
- Text building that can be unit tested without WPF or a clipboard.
- The exact format from the specs, identical between the preset and group buttons.

**Non-Goals:**
- An option to include secret fields, or to include notes, colors or group names in the text.
- Copy all from the tray menu or for a search result set.
- A setting for the format or the divider.

## Decisions

### 1. A pure static formatter
`CopyAllFormatter` in `Services/` has `FormatPreset(Preset) → CopyAllResult` and `FormatPresets(IEnumerable<Preset>) → CopyAllResult`. `CopyAllResult` holds `Text` (null when nothing is left), `PresetCount` (presets included) and `SkippedSecret` (true when a filled secret field was left out).

- It filters `!f.IsSecret && !string.IsNullOrEmpty(f.Value)`. Whitespace-only values count as values, consistent with `FieldViewModel.IsEmpty`.
- Lines are joined with `"\r\n"`. Fields are separated by one blank line, and presets by `"\r\n\r\n----\r\n\r\n"`. Values are copied verbatim, so a value that is itself `----` is not escaped. This is a plain-text convenience, not a parseable format.
- Why a separate class instead of code in `MainWindow`: it is the only part with real rules, and unit tests can cover all of them without an STA thread or touching the user's clipboard.
- Alternative considered: putting `ToClipboardText()` on `Preset`. Rejected because the model shouldn't know about clipboard presentation or secret filtering rules.

### 2. Group order = list order, independent of search
`MainWindow` builds a short-lived second `ListCollectionView` over `_presets`, with the list's culture, `IsInGroup` as its only filter, and the same `SortDescription` added by one shared `SortLikeTheList` method. It doesn't read `_view`, because `_view` also applies the search filter, which the spec excludes. A view of the same kind sorts with exactly the comparer WPF uses for the list, which a hand-written `OrderBy` might not match (WPF compares with the view's culture, not always the current culture). The view is detached from `_presets` right after reading it.

### 3. Plain clipboard text
`ClipboardService.SetText(text, isSecret: false)`. Since secrets are filtered out, marking the data as excluded from history would only make Copy all less useful. Failures reuse `Toast.CopyFailed`.

### 4. UI placement
- Preset: a `SecondaryButton` "📋 Copy all" left of Edit in the detail header, with the tooltip `Ctrl+Shift+C`. It is shown whenever a preset is shown. A preset with nothing copyable gets the "nothing to copy" toast instead of a disabled button, so the user learns why.
- Group: a 📋 `IconButton` in the side menu row before ✏️ and 🗑, with the tooltip "Copy all presets in this group". Unlike rename and delete, it works for "All presets". It is disabled when the selected entry has no presets. Its enabled state is updated wherever the group buttons are refreshed today, and after preset add, delete or move.
- Shortcut: `Window_PreviewKeyDown` checks `Ctrl+Shift+C` before the `Ctrl`-only early return.
- Narrow header: at the minimum window size, Copy all, Edit and Delete leave the preset name very little room. Copy all is the newest of the three and has a shortcut, so it gives up its label first. When the name would get less than 160 DIP with the label shown, the button's content becomes "📋". The tooltip stays, and `AutomationProperties.Name` keeps the full `Main.CopyAll` text so screen readers still say "Copy all".
  - The check runs when the header or its button row changes size. That covers window and splitter resizes and language changes. Display size scales the whole window with a `LayoutTransform`, so the widths in the check are unscaled DIP and one threshold fits every size.
  - The room the name would get with the label is the name's current width. When the button is already icon-only, the label's width is subtracted; it is measured with `FormattedText` in the button's font. Both states compute the same number, so the button doesn't flip back and forth. A small margin before the label comes back absorbs rounding.
  - Alternatives considered: going icon-only whenever the name is trimmed (rejected: the button would change from one preset to the next) and a fixed window width (rejected: the splitters and the language change the room).

### 5. Text
New keys in `en.xaml` and `fil.xaml`: `Main.CopyAll`, `Main.CopyAll.ToolTip`, `Main.CopyGroup.ToolTip`, `Toast.CopiedAll` (preset), `Toast.CopiedGroup` (count + group name) and `Toast.CopiedGroup.One` (for exactly one preset, so English reads "1 preset"), `Toast.SecretsSkipped` (appended sentence), `Toast.NothingToCopy`. "All presets" uses its existing display name in `Toast.CopiedGroup`.

## Risks / Trade-offs

- [The user expects the password to be included] → The toast says hidden fields were left out, and the user guide explains why: secret values stay out of clipboard history.
- [The list sort and the group copy sort drift apart] → One shared comparer or key in code, and a comment. The formatter tests don't cover this, so check it in the app.
- [A long toast at large display sizes] → Keep toast text short. The secret note is one short sentence.
- [The header gets crowded at 150% with a narrow detail column] → Copy all drops to its icon (decision 4). Check at the minimum window size and 150%.

## Migration Plan

None. No saved data changes. Rollback means reverting the commits.
