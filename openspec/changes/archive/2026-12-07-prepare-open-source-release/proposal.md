# Proposal

## Why

Clipboard Manager is about to become a public GitHub repository: a portfolio project for job applications, and a tool other developers can clone, build and use. Right now the repository holds only source code. There is no README, license, build/test instructions, automated checks, or downloadable release, and the first-run sample data is named after real companies. A visitor can't tell what the app does, whether they may use it, or how to run it. A reviewer has no tests or CI to judge quality by.

This change is the foundation the other two planned changes build on (`add-language-settings`, `add-in-app-help`). It adds the test project and the docs those changes extend, so it is implemented first.

## What Changes

- **Generic sample presets.** A new vault gets two neutral sample presets (a work account and a personal account) instead of presets named after real companies. Existing vaults are untouched.
- **Release packaging.** Pushing a version tag (e.g. `v1.0.0`) builds a self-contained, single-file Windows x64 `.exe` that runs without .NET installed, and publishes it with a SHA-256 checksum on GitHub Releases. The version is embedded in the `.exe` file properties.
- **Shared project metadata.** One `Directory.Build.props` holds the version (1.0.0), author, copyright and repository URL. The URL is a single placeholder (`YOUR-USERNAME/ClipboardManagerApp`) until the GitHub repo exists.
- **Typed vault errors.** `VaultService` reports "wrong Windows account" and "damaged file" as typed errors instead of Tagalog message strings. The UI maps them to messages, and tests can assert on them. (No visible behavior change.)
- **Automated tests.** A new xUnit project covers vault encryption round-trips, wrong PIN, PIN change, reset, damaged/foreign vault files, crash-safe saving, preferences load/save/fallback, and display-size snapping.
- **Continuous integration.** A GitHub Actions workflow builds, tests and validates the OpenSpec specs on every push and pull request.
- **Repository documentation.** `README.md`, `LICENSE` (MIT), `CONTRIBUTING.md`, `SECURITY.md`, `CODE_OF_CONDUCT.md`, `CHANGELOG.md`, and issue/PR templates.
- **Developer tooling.** `.editorconfig` (matching the current code style), `.gitattributes`, `global.json`, a publish profile, and `.gitignore` additions.

## Capabilities

### New Capabilities
- `release-packaging`: what a published release contains and how it can be verified (standalone executable, checksum, embedded version).

### Modified Capabilities
- `preset-management`: the "Sample presets for a new vault" requirement changes from employer-specific names to generic sample presets.

## Impact

- **Code:** `Models/Models.cs` (sample presets), `Services/VaultService.cs` (typed errors), `Views/UnlockWindow.xaml.cs` (error mapping), `Views/PresetEditorWindow.xaml` (example text in the name hint), `ClipboardManager.csproj` (metadata moves to `Directory.Build.props`).
- **New files:** `tests/ClipboardManager.Tests/`, `.github/workflows/ci.yml`, `.github/workflows/release.yml`, `.github/ISSUE_TEMPLATE/*`, `.github/pull_request_template.md`, `src/ClipboardManager/Properties/PublishProfiles/win-x64.pubxml`, plus the root docs and tooling files listed above.
- **Dependencies:** test-only NuGet packages (xUnit, test SDK, runner). The app itself gains no dependency.
- **Users:** none for existing users. The sample presets only matter for brand-new vaults.
