# Copyright (C) 2026- marinusmaurice@outlook.com
<#
.SYNOPSIS
Writes the notes of a GitHub release from CHANGELOG.md.
.DESCRIPTION
The notes are the version's section, the sections of the versions before it that were never released (no tag, or its build failed),
a link to all commits since the last released version, and what's in each zip.
.EXAMPLE
.\Build\New-ReleaseNotes.ps1 -Tag v7.40.4.0 -Repository marinusmaurice/dnSpy -OutFile notes.md
#>
param(
	[Parameter(Mandatory)][string]$Tag,
	[Parameter(Mandatory)][string]$Repository,
	[Parameter(Mandatory)][string]$OutFile,
	# The tags of the published releases. Default: ask GitHub. Git's tags can't be used: a tag whose build failed has no release.
	[string[]]$ReleasedTags
)
$ErrorActionPreference = 'Stop'

$version = $Tag.TrimStart('v')
if (-not $ReleasedTags) {
	[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
	$headers = @{}
	if ($env:GITHUB_TOKEN) { $headers.Authorization = "Bearer $env:GITHUB_TOKEN" }
	$ReleasedTags = @()
	for ($page = 1; ; $page++) {
		# A short network problem shouldn't fail the build
		for ($try = 1; ; $try++) {
			try {
				$releases = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repository/releases?per_page=100&page=$page" -Headers $headers -UseBasicParsing
				break
			}
			catch {
				if ($try -eq 5) { throw }
				Write-Host "Couldn't get the releases, trying again: $_"
				Start-Sleep -Seconds (5 * $try)
			}
		}
		$ReleasedTags += @($releases | Where-Object { -not $_.draft } | ForEach-Object { $_.tag_name })
		if (@($releases).Count -lt 100) { break }
	}
}

# The sections from this version down to the last released version (not included), newest first
$sections = New-Object System.Collections.Generic.List[object]
$previous = $null
foreach ($line in Get-Content (Join-Path $PSScriptRoot '..\CHANGELOG.md') -Encoding utf8) {
	if ($line -match '^## (.+)$') {
		$name = $Matches[1].Trim()
		if ($sections.Count -eq 0) {
			if ($name -ne $version) { continue }
		}
		elseif ($ReleasedTags -contains "v$name") {
			$previous = $name
			break
		}
		$sections.Add([pscustomobject]@{ Name = $name; Lines = New-Object System.Collections.Generic.List[string] })
	}
	elseif ($sections.Count -ne 0) {
		$sections[$sections.Count - 1].Lines.Add($line)
	}
}

$notes = ''
if ($sections.Count -ne 0) { $notes = ($sections[0].Lines -join "`n").Trim() }
if (-not $notes) {
	# Pre-releases (v7.0.0-beta.1) don't need a section
	if (-not $version.Contains('-')) { throw "CHANGELOG.md has no '## $version' section" }
	$notes = 'Pre-release.'
}
# Without an earlier release, the other sections would be the whole changelog
if ($previous) {
	for ($i = 1; $i -lt $sections.Count; $i++) {
		$notes += "`n`n## $($sections[$i].Name)`n`n" + ($sections[$i].Lines -join "`n").Trim()
	}
	$notes += "`n`n**Full Changelog**: https://github.com/$Repository/compare/v$previous...$Tag"
}
$notes += "`n" + (@(
	''
	'### Downloads'
	''
	'- `dnSpy-netframework.zip`: needs .NET Framework 4.8 (dnSpy.exe = 64-bit, dnSpy-x86.exe = 32-bit)'
	'- `dnSpy-net-win64.zip` / `dnSpy-net-win32.zip`: self-contained .NET 10, no runtime install needed'
	''
	'dnSpy 7.3 and later can update themselves (Help > Check for Updates). If your antivirus software complains, it''s a false positive.'
) -join "`n") + "`n"

# UTF-8 without a BOM, also in Windows PowerShell
$path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutFile)
[System.IO.File]::WriteAllText($path, $notes, (New-Object System.Text.UTF8Encoding $false))
