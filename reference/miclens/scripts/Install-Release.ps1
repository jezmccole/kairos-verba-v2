param([string]$Version = '1.1.0', [switch]$NoLaunch)
$ErrorActionPreference = 'Stop'
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw 'Use a release version such as 1.1.0.' }
$projectRoot = Split-Path $PSScriptRoot -Parent
$releaseFolder = Join-Path $projectRoot "outputs\releases\$Version"
$manifest = Get-Content (Join-Path $releaseFolder 'release.json') -Raw | ConvertFrom-Json
$candidate = Join-Path $releaseFolder 'MicLens.exe'
$target = Join-Path $projectRoot 'outputs\MicLens.exe'
if ((Get-FileHash $candidate -Algorithm SHA256).Hash -ne $manifest.sha256) { throw 'Release file does not match its manifest. Nothing installed.' }
$newVersion = [version][Diagnostics.FileVersionInfo]::GetVersionInfo($candidate).FileVersion
if ($newVersion -ne [version]($manifest.version + '.0')) { throw 'Release version mismatch. Nothing installed.' }
if (Test-Path $target) {
 $versionText = [Diagnostics.FileVersionInfo]::GetVersionInfo($target).FileVersion
 $currentVersion = if ($versionText) { [version]$versionText } else { [version]'0.0.0.0' }
 if ($currentVersion -gt $newVersion) { throw "Installed version $currentVersion is newer. Downgrade refused." }
 $same = (Get-FileHash $target -Algorithm SHA256).Hash -eq $manifest.sha256
 if ($currentVersion -eq $newVersion -and !$same) { throw 'A different build of the same version is installed. Refusing to overwrite it.' }
 if (!$same) {
  try { Copy-Item -LiteralPath $candidate -Destination $target -Force }
  catch { Write-Output 'MicLens is still running or the file is unavailable. Right-click MicLens > Exit, then run Update-MicLens.cmd again. Your current application was kept.'; exit 2 }
 }
} else { Copy-Item -LiteralPath $candidate -Destination $target }
$legacyFolder = Join-Path $projectRoot 'outputs\update'
if (Test-Path -LiteralPath $legacyFolder) {
 $resolvedLegacy = (Resolve-Path -LiteralPath $legacyFolder).Path
 $expectedLegacy = [IO.Path]::GetFullPath((Join-Path $projectRoot 'outputs\update'))
 if ($resolvedLegacy -ne $expectedLegacy) { throw 'Unexpected legacy folder path.' }
 $archiveFolder = Join-Path $projectRoot 'archive\prototypes\legacy-staged-update'
 if (!(Test-Path $archiveFolder)) { try { Move-Item -LiteralPath $resolvedLegacy -Destination $archiveFolder -ErrorAction Stop } catch { Write-Output 'Legacy staged copy remains open; it will be archived after you exit it and run this updater again.' } }
}
Write-Output "MicLens $newVersion is installed."
if (!$NoLaunch) { Start-Process -FilePath $target }



