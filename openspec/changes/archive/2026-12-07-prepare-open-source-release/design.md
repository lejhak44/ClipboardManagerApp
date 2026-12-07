# Design

## Context

- Single WPF project (`src/ClipboardManager`, `net10.0-windows`, WinExe) in `ClipboardManagerApp.slnx`. No tests, no CI, no NuGet dependencies.
- Services already accept a file path (`new VaultService(path)`, `new SettingsService(path)`), and `AppPaths` honors `CLIPBOARDMANAGER_DATA_DIR`. Tests can therefore isolate their data without new hooks in production code.
- `VaultService.TryUnlock` throws `InvalidDataException` with Tagalog text, so tests can't tell the two failure kinds apart, and the later localization change can't translate them.
- A hand-made single-file build (~75 MB) sits in the git-ignored `publish/` folder. Its flags were never written down.
- Planned follow-ups `add-language-settings` and `add-in-app-help` extend the test project, README and CONTRIBUTING created here.

## Goals / Non-Goals

**Goals:**
- A stranger can understand, download, verify, build and test the project from the repository alone.
- Every push and PR is checked by the same build/test/spec-validation commands a contributor runs locally.
- Releases are reproducible from a tag, with no manual packaging.

**Non-Goals:**
- Code signing. It costs money and needs a verified identity. The README explains the SmartScreen prompt instead.
- An installer (MSI/MSIX) or winget/Chocolatey packages.
- Screenshots. They are taken in `add-in-app-help`, once the UI is final (English text, Help button).
- Localizing anything. That is `add-language-settings`.

## Decisions

### MIT license
MIT is the most widely understood permissive license. It lets anyone use, fork and learn from a portfolio project with the least friction.
- *Apache-2.0*: adds a patent grant that matters little for a small desktop tool, and is longer to read.
- *GPL-3.0*: its copyleft would stop some readers from reusing code at work, which works against the portfolio goal.

### One `Directory.Build.props` for shared metadata
`Version`, `Authors`, `Copyright`, `Product` and `RepositoryUrl` live in a root `Directory.Build.props`, which applies to the app and the tests. The app exposes the URL through `<AssemblyMetadata Include="RepositoryUrl" .../>`, which the About screen reads in `add-in-app-help`. Until the GitHub repository exists, the URL is the single placeholder `https://github.com/YOUR-USERNAME/ClipboardManagerApp`.
- *Alternative*: hard-code the version in the csproj and the URL in C#. That gives two places to forget, and the docs would drift.

### xUnit test project that references the app
`tests/ClipboardManager.Tests` targets `net10.0-windows` with `UseWPF`, and references the WinExe project directly. The services are already public, so no `InternalsVisibleTo` is needed. Each test uses its own temporary folder and deletes it afterwards.
- *Why xUnit*: it is the most common choice in .NET open source and the default `dotnet new` template, so contributors already know it.
- *Real crypto in tests*: tests use the real PBKDF2 iteration count. Each vault test costs about half a second. The suite stays small, and testing a weakened configuration would prove nothing about the shipped one.

### Typed vault errors
Add `VaultException` with a `VaultError` value: `WrongAccount` (DPAPI can't unprotect the file) or `Damaged` (bad header). `UnlockWindow` maps each value to its message. The message text stays Tagalog for now, and `add-language-settings` translates it. Other exceptions (I/O) still show `ex.Message`.

### Sample presets are generic
`VaultData.CreateDefault()` returns "Work account" (red `#DC2626`) and "Personal account" (blue `#2563EB`), each with Email plus a secret Password field. The editor's example text no longer names a real company. Existing vaults are never rewritten, because sample presets are created only together with a new vault.

### Release from tags through GitHub Actions
`release.yml` runs on `v*.*.*` tags on `windows-latest`:
1. It fails unless the tag equals `<Version>` in `Directory.Build.props`. One source of truth, and forgetting to bump the version can't happen silently.
2. It fails if `RepositoryUrl` still contains `YOUR-USERNAME`, so placeholder links never ship.
3. It runs the tests, then `dotnet publish -p:PublishProfile=win-x64`.
4. It writes `ClipboardManager-<ver>-win-x64.exe` and a `.sha256` file, then runs `gh release create` with the built-in `GITHUB_TOKEN` and `--generate-notes`.

The publish profile `Properties/PublishProfiles/win-x64.pubxml` records the flags: `SelfContained`, `PublishSingleFile`, `IncludeNativeLibrariesForSelfExtract`, `EnableCompressionInSingleFile`, `DebugType=embedded`. The same command works locally.
- *Why `gh` rather than a marketplace release action*: `gh` is already on GitHub-hosted runners, so the workflow trusts no extra third-party code.
- *Why self-contained*: end users don't need to install .NET (see the release-packaging spec). Developers still build the small framework-dependent version with `dotnet build` and `dotnet run`.

### CI workflow
`ci.yml` runs on pushes to `main` and on all PRs, in two jobs:
- **build-test** (`windows-latest`, because WPF and DPAPI need Windows): `setup-dotnet` 10.0.x, then `dotnet build -c Release -warnaserror`, then `dotnet test -c Release --no-build`.
- **specs** (`ubuntu-latest`): `npx --yes @fission-ai/openspec@2 validate --all --strict`. The OpenSpec major version is pinned so a future CLI can't break the build without a deliberate update.

Workflows only use official `actions/*` actions, pinned to a major version.

### `global.json` sets a minimum, not an exact SDK
`{"sdk": {"version": "10.0.100", "rollForward": "latestMajor"}}`. A contributor with only an older SDK gets a clear "requires 10.0.100" error, and anyone with SDK 10 or newer can build without installing an extra SDK.

### Code style is written down, not changed
`.editorconfig` records the conventions the code already follows: 4-space indentation, file-scoped namespaces, `_camelCase` private fields, `s_camelCase` private statics, braces optional for single-line `if`. `.gitattributes` normalizes line endings (`* text=auto`) and marks `.ico` and `.png` as binary. Existing files are not reformatted.

### Documentation set
- **README.md** (English): pitch, features, download and verification steps (with the SmartScreen note), build from source, a short "how to use", security model summary, tech highlights for reviewers, project structure, how the project is planned with OpenSpec, roadmap, license.
- **CONTRIBUTING.md**: prerequisites, build/run/test, *always use `CLIPBOARDMANAGER_DATA_DIR` while developing*, project layout, code style, GitHub-flow branching (`feature/<kebab>`, `bugfix/<kebab>`), the OpenSpec propose → apply → archive loop, PR checklist, and how to release.
- **SECURITY.md**: supported versions, private reporting through GitHub Security Advisories, and an honest threat model (what is and isn't protected).
- **CODE_OF_CONDUCT.md**: adopts Contributor Covenant 2.1 by reference.
- **CHANGELOG.md** in Keep a Changelog format.
- Issue forms (bug, feature) and a PR template that asks for the OpenSpec change name and the test evidence.

## Risks / Trade-offs

- [The unsigned `.exe` triggers SmartScreen] → The README explains "More info → Run anyway" and how to check the SHA-256. Signing is listed on the roadmap.
- [The self-contained `.exe` is large, tens of MB] → Single-file compression cuts the size. The README offers building from source for anyone who wants the small framework-dependent build.
- [Vault tests are slow because of 600k PBKDF2 iterations] → The vault suite stays focused, roughly 10 tests.
- [DPAPI tests only run on Windows] → The test project is Windows-only by design, and CI uses `windows-latest`.
- [The placeholder repository URL could slip into a release] → The release workflow refuses to publish while `YOUR-USERNAME` is present.
- [New compiler or analyzer warnings in a future SDK would break `-warnaserror` in CI] → CI pins SDK 10.0.x. Moving to a new SDK is a deliberate change.

## Migration Plan

Users need no migration. Existing vaults and preferences are untouched. For maintainers, after the repository is created on GitHub: replace `YOUR-USERNAME` (one value in `Directory.Build.props`, plus the badge links in README), push `main`, then tag `v1.0.0` to produce the first release.

## Open Questions

- The copyright holder name for `LICENSE` and `Authors` comes from the git author name the maintainer gives at commit time. Until then a placeholder is used. It doesn't affect the approach.
