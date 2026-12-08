<#
.SYNOPSIS
    Stops a release unless the tag matches the project version and no placeholders are left.

.DESCRIPTION
    Used by .github/workflows/release.yml, and handy to run locally before pushing a tag.
    - The tag must look like v<major>.<minor>.<patch> and equal <Version> in Directory.Build.props.
    - No YOUR-USERNAME or YOUR-NAME placeholder may remain in the repository (outside openspec/, this script,
      and AppInfo.cs and its test, which name the placeholder on purpose to hide a placeholder link).
    Prints the version, and writes "version=<x.y.z>" to $env:GITHUB_OUTPUT when running in GitHub Actions.

.EXAMPLE
    ./.github/scripts/check-release.ps1 -Tag v1.0.0
#>
param(
    [Parameter(Mandatory = $true)] [string] $Tag,
    # Defaults to the repository root, two folders up from this script.
    [string] $RepoRoot
)

$ErrorActionPreference = 'Stop'

# Set here, not as the parameter default: Windows PowerShell 5.1 leaves $PSScriptRoot empty in parameter defaults.
if (-not $RepoRoot) { $RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path }

if ($Tag -notmatch '^v(\d+\.\d+\.\d+)$') {
    throw "Tag '$Tag' is not in the form v<major>.<minor>.<patch>, for example v1.2.0."
}
$tagVersion = $Matches[1]

$propsPath = Join-Path $RepoRoot 'Directory.Build.props'
[xml] $props = Get-Content -Raw $propsPath
$version = @($props.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ })[0]
if ($version -ne $tagVersion) {
    throw "Tag $Tag doesn't match <Version>$version</Version> in Directory.Build.props. Bump the version (and CHANGELOG.md) or fix the tag."
}

Push-Location $RepoRoot
try {
    # Tracked and untracked (but not ignored) files, so this also works before committing.
    # AppInfo.cs and HelpServiceTests.cs mention the placeholder on purpose: the About screen hides the
    # website link while the URL is still a placeholder. They hold no links themselves.
    $found = git grep --untracked -n -E 'YOUR-(USERNAME|NAME)' -- . ':(exclude)openspec' ':(exclude).github/scripts/check-release.ps1' `
        ':(exclude)src/ClipboardManager/Services/AppInfo.cs' ':(exclude)tests/ClipboardManager.Tests/HelpServiceTests.cs'
    # git grep exits with 0 when it finds a match, 1 when it finds none (the good case) and 2 or more on an error.
    $grepExit = $LASTEXITCODE
}
finally {
    Pop-Location
}
if ($grepExit -gt 1) {
    throw "git grep failed with exit code $grepExit while looking for placeholders."
}
if ($grepExit -eq 0) {
    throw "Placeholders are still in the repository. Replace them with the real GitHub user name and author name:`n$($found -join "`n")"
}

Write-Output "Release checks passed for version $version."
if ($env:GITHUB_OUTPUT) {
    "version=$version" | Out-File -FilePath $env:GITHUB_OUTPUT -Append -Encoding utf8
}

# GitHub's pwsh steps end with "exit $LASTEXITCODE", which would still hold the 1 from git grep above.
exit 0
