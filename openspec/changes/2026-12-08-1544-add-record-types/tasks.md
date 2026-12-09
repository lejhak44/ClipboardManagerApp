## 1. Record types

- [ ] 1.1 Add the record type table and take the editor's default fields from its Login entry; verify a test checks each type's labels and secret flags exist in `en` and `fil`
- [ ] 1.2 Add the type pills for new presets (replace while all values are empty, else append); verify the three spec scenarios

## 2. Copy all

- [ ] 2.1 Add the copy-all text method on `Preset`; verify with tests: field order, secrets and empty values left out, empty result
- [ ] 2.2 Add the Copy all button and its toasts; verify by pasting into Notepad

## 3. Finish

- [ ] 3.1 Add strings to `en.xaml` and `fil.xaml`; update both user guides, README and CHANGELOG; verify `dotnet build` with no warnings and `dotnet test` pass
