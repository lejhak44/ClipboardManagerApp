# release-packaging Specification

## Purpose

Defines what a published release of Clipboard Manager contains, so anyone can download, verify and run it without building from source.

## Requirements

### Requirement: Standalone executable per release
Each released version SHALL be published as one Windows x64 `.exe` file that runs on Windows 10 or later without installing .NET or any other runtime.

#### Scenario: Run on a clean PC
- **WHEN** a user downloads the release `.exe` to a Windows PC with no .NET runtime installed and double-clicks it
- **THEN** the app starts and shows the PIN screen

### Requirement: Published checksum
Each release SHALL include a SHA-256 checksum of the `.exe`, so users can check that the download was not altered.

#### Scenario: Verify the download
- **WHEN** a user computes the SHA-256 hash of the downloaded `.exe`
- **THEN** it matches the checksum published with that release

### Requirement: Version embedded in the executable
The `.exe` SHALL carry the release version in its Windows file properties, and that version SHALL match the release tag.

#### Scenario: Check the version in Explorer
- **WHEN** a user opens Properties → Details on the `.exe` from release `v1.0.0`
- **THEN** the file and product version read 1.0.0

### Requirement: Releases are built from tagged sources
A release SHALL be produced only from a version tag (`v<major>.<minor>.<patch>`) in the repository, so every download can be traced to the exact source that built it.

#### Scenario: Tag pushed
- **WHEN** a maintainer pushes the tag `v1.2.0`
- **THEN** a GitHub release named for that version is created with the `.exe` and its checksum attached
