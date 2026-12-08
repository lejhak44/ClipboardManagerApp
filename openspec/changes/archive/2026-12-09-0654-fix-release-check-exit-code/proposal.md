# Proposal

## Why

Pushing the tag `v1.0.0` did not create a release. The release workflow stopped at its first step, "Check the tag, the version and placeholders", with exit code 1, although the script had printed "Release checks passed for version 1.0.0."

The script's last native command is `git grep`, which exits with 1 when it finds nothing: the passing case. GitHub's `pwsh` steps end with `exit $LASTEXITCODE`, so that 1 became the step's result. Running the script by hand hid the problem, because nobody checked its exit code. Until this is fixed every release fails, which breaks the existing `release-packaging` requirement "Releases are built from tagged sources".

## What Changes

- `.github/scripts/check-release.ps1` reads the exit code of `git grep` itself: 0 means placeholders were found (fail and list them), 1 means none were found (pass), and anything higher means git failed (fail with that code).
- The script ends with `exit 0` once every check has passed, so the exit code of a native command can't decide the step's result.
- No app code changes. Requirements are unchanged: this restores the behavior `release-packaging` already specifies.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. `.openspec.yaml` sets `skip_specs: true`.

## Impact

- Affected file: `.github/scripts/check-release.ps1`.
- The tag `v1.0.0` on GitHub points at a commit with the old script and produced no release. Once this fix is on `main`, the tag moves to the fixed commit and is pushed again.
