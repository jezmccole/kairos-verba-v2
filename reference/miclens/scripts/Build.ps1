param([string]$Version = '1.1.0')
$ErrorActionPreference = 'Stop'
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw 'Use a release version such as 1.1.0.' }
$projectRoot = Split-Path $PSScriptRoot -Parent
$releaseFolder = Join-Path $projectRoot "outputs\releases\$Version"
New-Item -ItemType Directory -Path $releaseFolder -Force | Out-Null
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source = Join-Path $projectRoot 'src\MicLens.cs'
$icon = Join-Path $projectRoot 'assets\Lens.ico'
$binary = Join-Path $releaseFolder 'MicLens.exe'
if (Test-Path (Join-Path $releaseFolder 'release.json')) { throw 'This release already exists. Increment the source and release version to create another build.' }
& $compiler /nologo /target:winexe /platform:x64 /optimize+ "/win32icon:$icon" "/out:$binary" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll $source
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$builtVersion = [Diagnostics.FileVersionInfo]::GetVersionInfo($binary).FileVersion
if ([version]$builtVersion -ne [version]($Version + '.0')) { throw 'Source version does not match release folder.' }
[ordered]@{version=$Version;file='MicLens.exe';sha256=(Get-FileHash -LiteralPath $binary -Algorithm SHA256).Hash} | ConvertTo-Json | Set-Content (Join-Path $releaseFolder 'release.json') -Encoding UTF8
Write-Output "Built MicLens $Version. Main executable was not replaced."


