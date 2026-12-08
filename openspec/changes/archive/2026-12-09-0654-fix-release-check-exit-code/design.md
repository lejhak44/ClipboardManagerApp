# Design

## Context

The release workflow runs `check-release.ps1` in a `shell: pwsh` step. GitHub wraps such a step: it sets `$ErrorActionPreference = 'stop'` before the script and runs `if ((Test-Path -LiteralPath variable:\LASTEXITCODE)) { exit $LASTEXITCODE }` after it. Unless the script exits explicitly, the step's result is therefore the exit code of the last native command it ran.

## Goals / Non-Goals

**Goals:**

- The step passes exactly when every check passes, and fails for a tag that doesn't match the version, a leftover placeholder, or a git error.
- The same result by hand on Windows PowerShell 5.1 and in CI on PowerShell 7.

**Non-Goals:**

- Changing what the script checks.
- Changing the workflow file.

## Decisions

- **Check `$LASTEXITCODE` right after `git grep`.** Exit code 1 (no match) is the good case, and a code above 1 is reported as a git error. The alternative, `git grep -q` with `$?`, would lose the list of matches the error message shows.
- **End with `exit 0`.** Resetting `$global:LASTEXITCODE` would also work, but only because of how GitHub's wrapper happens to be written. An explicit exit states the intent.
- **Verify the way GitHub runs it.** The earlier manual runs piped the output and never saw the exit code. The check is now run through a copy of GitHub's wrapper, and the exit code is checked for a passing and two failing cases.

## Risks / Trade-offs

- [Moving the `v1.0.0` tag rewrites a published ref] → It never produced a release or a download, and it was public for minutes. Anyone who fetched it can update it with `git fetch --tags --force`.
