# Tasks

## 1. Repository tooling and shared metadata

- [x] 1.1 Add `.gitattributes` (`* text=auto`, binary `*.ico`/`*.png`) and `.editorconfig` that records the existing C# conventions; verify `git add --renormalize . && git status` shows no unexpected content changes
- [x] 1.2 Add `global.json` (minimum SDK 10.0.100, `rollForward: latestMajor`) and extend `.gitignore` (`.claude/settings.local.json`, test results); verify `dotnet --version` resolves inside the repo
- [x] 1.3 Add root `Directory.Build.props` with `Version` 1.0.0, `Authors`, `Copyright`, `Product`, `RepositoryUrl` (placeholder) and an `AssemblyMetadata` item for the URL, and remove the duplicated `Product` from the csproj; verify `dotnet build -c Release` succeeds and the built exe's `VersionInfo.FileVersion` is 1.0.0

## 2. Community documents

- [x] 2.1 Add `LICENSE` (MIT), `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1 by reference) and `SECURITY.md` (supported versions, private reporting, threat model); verify every claim in the threat model against `VaultService` and `ClipboardService`
- [x] 2.2 Add `CONTRIBUTING.md` covering prerequisites, build/run, `CLIPBOARDMANAGER_DATA_DIR`, project layout, code style, GitHub-flow branching and the OpenSpec workflow; verify each command in it runs as written from a clean clone
- [x] 2.3 Add `.github/ISSUE_TEMPLATE/bug_report.yml`, `feature_request.yml`, `config.yml` and `.github/pull_request_template.md`; verify each YAML file parses

## 3. Test project and typed vault errors

- [x] 3.1 Create `tests/ClipboardManager.Tests` (xUnit, `net10.0-windows`, references the app) and add it to `ClipboardManagerApp.slnx`; verify `dotnet test` discovers and runs a smoke test
- [x] 3.2 Add `VaultException`/`VaultError` (`WrongAccount`, `Damaged`) to `VaultService` and map them to the existing messages in `UnlockWindow`; verify the PIN screen still shows the same message for a foreign and for a damaged vault file
- [x] 3.3 Write vault tests: create then unlock, wrong PIN returns false, `VerifyPin`, `ChangePin` (old PIN fails, new works), `Reset` deletes the file, damaged header throws `Damaged`, non-DPAPI bytes throw `WrongAccount`, no `.tmp` file left after save, file contains no plaintext; verify `dotnet test` passes
- [x] 3.4 Write `SettingsService` tests (missing file gives defaults with `IsNew`, save/load round-trip, invalid JSON gives defaults) and `UiScaleService.Snap`/`Step` tests; verify `dotnet test` passes
- [x] 3.5 Add a "Running tests" section to `CONTRIBUTING.md`; verify the documented command matches CI

## 4. Generic sample presets

- [x] 4.1 Change `VaultData.CreateDefault()` to "Work account" and "Personal account" and remove the company name from the preset editor's example text; verify a test asserts two presets, each with an Email field and a secret Password field, and that the English sample names are exactly "Work account" and "Personal account"
- [x] 4.2 Verify with `CLIPBOARDMANAGER_DATA_DIR` pointing to an empty temp folder that creating a vault lists the two new sample presets, and that an existing vault keeps its presets unchanged

## 5. Continuous integration

- [x] 5.1 Add `.github/workflows/ci.yml` (build-test on `windows-latest` with `-warnaserror`; OpenSpec `validate --all --strict` on `ubuntu-latest`), using the current major versions of the official `actions/*` actions; verify the same commands pass locally and the YAML parses
- [x] 5.2 Fix any build warnings that `-warnaserror` would turn into failures; verify `dotnet build -c Release -warnaserror` exits 0

## 6. Release packaging

- [x] 6.1 Add `src/ClipboardManager/Properties/PublishProfiles/win-x64.pubxml` (self-contained, single file, compressed, embedded symbols, output to `publish/`); verify `dotnet publish src/ClipboardManager -p:PublishProfile=win-x64` produces one `.exe` that starts with an empty `CLIPBOARDMANAGER_DATA_DIR`
- [x] 6.2 Add `.github/workflows/release.yml` (tag/version guard, placeholder-URL guard, tests, publish, SHA-256, `gh release create`); verify the guard script logic locally with a matching and a mismatching version and the YAML parses
- [x] 6.3 Add a "Releasing" section to `CONTRIBUTING.md` (bump version, update CHANGELOG, tag, push); verify it matches the workflow's guards

## 7. README and changelog

- [x] 7.1 Write `README.md` (pitch, features, download and checksum steps, SmartScreen note, build from source, quick usage, security summary, tech highlights, project structure, OpenSpec section, roadmap, license) with CI and license badges using the placeholder URL; verify every relative link points to an existing file
- [x] 7.2 Add `CHANGELOG.md` with an `[Unreleased]` section and the 1.0.0 entry; verify the version matches `Directory.Build.props`

## 8. Integration check

- [x] 8.1 From a fresh clone of the working branch, run restore, `build -warnaserror`, `test`, `publish` and `openspec validate --all --strict`; verify all succeed with no tracked files changed

## Workflow follow-up

- Archive this change after the work is merged, so `release-packaging` and the updated `preset-management` spec move into `openspec/specs/`.
- After the GitHub repository exists, replace `YOUR-USERNAME` and tag `v1.0.0`.
