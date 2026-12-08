## Context

See proposal.md for motivation and the delta spec for behavior. Relevant current state:

- `MainWindow.xaml` has one grid with fixed columns for the side menu (170) and preset list (260), 12-pixel gaps and a `*` detail column. Window minimum width is 960.
- `MainWindow.RestoreWindowPlacement` / `SaveWindowPlacement` hold the on-screen and size-limit rules. They use flat `AppSettings` properties (`WindowLeft`, ...) and save when the window is hidden, on exit and on sign-out.
- `App.PlaceBesideMainWindow` positions a new Help window. `App.ShowHelp` replaces a Help window disabled by a modal dialog and copies its bounds.
- All windows scale their content with one `LayoutTransform` (`UiScaleService`).
- `UserGuideTests` requires every key named in `MainWindow.xaml.cs` to be documented.

## Goals / Non-Goals

**Goals:**
- Use the built-in `GridSplitter`; no custom drag code.
- One placement implementation for all windows.
- Width and placement rules testable without opening a window.

**Non-Goals:**
- See "Not included" in proposal.md.
- Converting saved window sizes when the display size changes (the main window does not do this today).

## Decisions

**Nested grids, one `GridSplitter` each.** The outer grid is side menu, divider, rest; the inner grid is preset list, divider, detail. Each splitter then sits between a fixed column and a `*` column, so it changes only the column on its left.
Alternative: two splitters in one grid. Rejected because a splitter between two fixed columns takes width from its neighbor, so the side menu could grow only by what the list can give up.

**A small pure function fits the widths.** Input: the chosen widths and the available width. Output: the widths to show and each column's maximum. Limits: side menu 140 to 320, preset list 220 to 520, detail at least 400. It runs on load, when the window size changes and after a drag, and shrinks the preset list before the side menu.

**The chosen widths change only when the user resizes.** They are stored as `AppSettings.SideMenuWidth` and `PresetListWidth` (nullable), written when a drag ends or after a key press on a splitter. Fitting a narrow window never writes them. Values are layout units before display scaling, so they hold across display sizes. The key handler must not name specific keys.

**Placement logic moves to a shared service.** A `WindowPlacement` record (left, top, width, height, maximized) with "restore" and "capture" functions, taken from the current `MainWindow` code. The main window keeps its existing flat settings and maps them to the record, so no settings migration is needed. All other windows share one new `AppSettings.Windows` dictionary keyed by window class name, so a window opts in with one call.

**Restore follows `ResizeMode`:** fixed-size dialogs get only their position, because their size follows their content. Every window saves when it closes, which includes app exit.
**Help:** falls back to `PlaceBesideMainWindow` when nothing is saved; the other windows fall back to their XAML startup location.

## Risks / Trade-offs

- [The main window's placement is lost if the process is force-killed] → Unchanged from today; hide, exit and sign-out still save it.
- [Moving the placement code could change main window behavior] → Keep the same rules and cover them with tests before switching the window over.
- [A size saved at 150% looks large after switching to 100%] → Same as the main window today; the screen limit still applies.
