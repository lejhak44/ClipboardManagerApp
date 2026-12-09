## 1. Text fields

- [ ] 1.1 Add `IsMultiline` to `CredentialField`; verify with a test that old vault JSON loads with it off and a round trip keeps it
- [ ] 1.2 Add "+ Text" and the multi-line editor row without the Hidden box, and the preview in the main window; verify Enter adds a line and a saved text keeps its lines

## 2. Placeholders

- [ ] 2.1 Add the function that lists `ask` labels and fills a text; verify with tests: date, time, repeated label, other braces untouched
- [ ] 2.2 Add the prompt window and call it from the copy step for Text fields only; verify Cancel leaves the clipboard unchanged and a password containing `{date}` is copied as stored
- [ ] 2.3 If Quick paste or Copy all exist, apply the same rules there; verify by copying a template from the quick paste box and that Copy all skips Text fields

## 3. Finish

- [ ] 3.1 Add strings to `en.xaml` and `fil.xaml`; update both user guides, README and CHANGELOG; verify `dotnet build` with no warnings and `dotnet test` pass
