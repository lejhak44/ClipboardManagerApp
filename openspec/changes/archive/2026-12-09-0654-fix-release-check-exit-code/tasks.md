# Tasks

## 1. Fix the release check

- [x] 1.1 In `check-release.ps1`, read the exit code of `git grep`: placeholders found → fail and list them, none found → continue, git error (above 1) → fail with the code
- [x] 1.2 End the script with `exit 0` once every check has passed

## 2. Verify

- [x] 2.1 Run the script the way GitHub's `pwsh` step does (stop on errors, then `exit $LASTEXITCODE`) and check the step's exit code: 0 for `v1.0.0`, not 0 for a tag that doesn't match the version and for a leftover placeholder
- [x] 2.2 `openspec validate --strict` passes for this change
